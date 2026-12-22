const IsNode = typeof process === 'object' && typeof process.send === 'function';

const activeRequestIds = new Set();

let runtimePromise = null;

async function startRuntime(frameworkUrl) {
    globalThis.dotnetSidecar = true;

    const { dotnet } = await import(`${frameworkUrl}/dotnet.js`);
    const { getAssemblyExports, getConfig } = await dotnet.create();
    const assemblyExports = await getAssemblyExports(getConfig().mainAssemblyName);

    return assemblyExports.War3Net.Toolkit.Wasm.ImageInterop;
}

function openImage(imageInterop, extension, fileBytes) {
    const info = {};
    const image = imageInterop.Open(extension, fileBytes, info);

    return { image, info };
}

function closeImage(imageInterop, image) {
    imageInterop.Close(image);
    image.dispose();
}

function decodeLevel(imageInterop, image, level) {
    const result = {};
    try {
        imageInterop.DecodeLevel(image, level, result);
        return result;
    } catch (error) {
        if (error instanceof WebAssembly.RuntimeError) {
            throw error;
        }

        return { errorMessage: error.message };
    }
}

function* decodeImage(imageInterop, image, info, preferredLevel) {
    yield { type: 'info', info };

    const firstLevel = preferredLevel < info.levelCount ? preferredLevel : 0;
    const otherLevels = Array.from({ length: info.levelCount }, (_, level) => level).filter(level => level !== firstLevel);
    for (const level of [firstLevel, ...otherLevels]) {
        yield { type: 'level', level, result: decodeLevel(imageInterop, image, level) };
    }

    yield { type: 'done' };
}

function post(message) {
    if (IsNode) {
        return new Promise(resolve => process.send(message, resolve));
    }

    postMessage(message);
}

function yieldToEventLoop() {
    return new Promise(resolve => setTimeout(resolve));
}

async function handleRequest({ requestId, extension, fileBytes, preferredLevel }) {
    activeRequestIds.add(requestId);

    let imageInterop = null;
    try {
        imageInterop = await runtimePromise;
        const { image, info } = openImage(imageInterop, extension, fileBytes);
        for (const message of decodeImage(imageInterop, image, info, preferredLevel)) {
            await post({ requestId, message });
            await yieldToEventLoop();

            if (!activeRequestIds.has(requestId)) {
                break;
            }
        }

        closeImage(imageInterop, image);
    } catch (error) {
        const isFatal = imageInterop === null || error instanceof WebAssembly.RuntimeError;
        await post({ requestId, message: { type: 'error', errorMessage: error.message }, isFatal });
    } finally {
        activeRequestIds.delete(requestId);
    }
}

function handleMessage(data) {
    if (data.frameworkUrl) {
        runtimePromise = startRuntime(data.frameworkUrl);
    } else if (data.cancelledRequestId) {
        activeRequestIds.delete(data.cancelledRequestId);
    } else {
        handleRequest(data);
    }
}

if (IsNode) {
    process.on('message', handleMessage);
    process.on('disconnect', () => process.exit());
} else {
    globalThis.onmessage = ({ data }) => handleMessage(data);
}
