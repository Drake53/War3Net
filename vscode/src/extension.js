const vscode = require('vscode');

const IsNode = typeof process === 'object' && typeof process.versions?.node === 'string';
const ReloadDelayMilliseconds = 200;

function startProcess(scriptUri, onMessage, onStop) {
    const { fork } = require('node:child_process');
    const child = fork(scriptUri.fsPath, {
        env: { ...process.env, ELECTRON_RUN_AS_NODE: '1' },
        execArgv: [],
        serialization: 'advanced',
        stdio: ['ignore', 'ignore', 'ignore', 'ipc'],
    });
    child.on('message', onMessage);
    child.on('error', onStop);
    child.on('exit', onStop);

    return {
        post: message => child.send(message),
        stop: () => child.kill(),
    };
}

function startWebWorker(scriptUri, onMessage, onStop) {
    const worker = new Worker(scriptUri.toString());
    worker.onmessage = ({ data }) => onMessage(data);
    worker.onerror = onStop;

    return {
        post: message => worker.postMessage(message),
        stop: () => {
            worker.terminate();
            onStop();
        },
    };
}

class ImageDecoder {
    constructor(extensionUri) {
        this._scriptUri = vscode.Uri.joinPath(extensionUri, 'src', 'decoderHost.js');
        this._frameworkUri = vscode.Uri.joinPath(extensionUri, 'wasm', 'wwwroot', '_framework');
        this._host = null;
        this._lastRequestId = 0;
        this._listeners = new Map();
    }

    start() {
        this._host ??= this._startHost();
    }

    decode(request, onMessage, abortSignal) {
        this.start();

        const requestId = ++this._lastRequestId;
        this._listeners.set(requestId, onMessage);
        this._host.post({ requestId, ...request });

        abortSignal.addEventListener('abort', () => {
            if (this._listeners.delete(requestId)) {
                this._host.post({ cancelledRequestId: requestId });
            }
        });
    }

    dispose() {
        this._host?.stop();
    }

    _startHost() {
        const handleMessage = ({ requestId, message, isFatal }) => {
            if (this._host !== host) {
                return;
            }

            const listener = this._listeners.get(requestId);
            if (message.type === 'done' || message.type === 'error') {
                this._listeners.delete(requestId);
            }

            listener?.(message);

            if (isFatal) {
                host.stop();
            }
        };

        const handleStop = () => {
            if (this._host !== host) {
                return;
            }

            const abandonedListeners = [...this._listeners.values()];
            this._listeners.clear();
            this._host = null;

            for (const listener of abandonedListeners) {
                listener({ type: 'error', errorMessage: 'The image decoder stopped unexpectedly.' });
            }
        };

        const host = (IsNode ? startProcess : startWebWorker)(this._scriptUri, handleMessage, handleStop);
        host.post({ frameworkUrl: this._frameworkUri.toString() });

        return host;
    }
}

class ImagePreviewProvider {
    static ViewType = 'war3net.blpViewer';

    constructor(extensionUri, imageDecoder) {
        this._mediaUri = vscode.Uri.joinPath(extensionUri, 'media');
        this._imageDecoder = imageDecoder;
    }

    openCustomDocument(uri) {
        return { uri, dispose() {} };
    }

    resolveCustomEditor(document, webviewPanel) {
        const { webview } = webviewPanel;
        const { uri } = document;
        const extension = uri.path.slice(uri.path.lastIndexOf('.'));

        const readFile = async () => {
            try {
                return { fileBytes: new Uint8Array(await vscode.workspace.fs.readFile(uri)) };
            } catch (error) {
                return { errorMessage: error.message };
            }
        };

        let filePromise = readFile();

        let abortController = new AbortController();

        const sendImage = async ({ fileId, preferredLevel }) => {
            abortController.abort();
            abortController = new AbortController();

            const { signal } = abortController;
            const { fileBytes, errorMessage } = await filePromise;
            if (signal.aborted) {
                return;
            }

            if (errorMessage) {
                webview.postMessage({ fileId, type: 'error', errorMessage });
            } else {
                this._imageDecoder.decode({ extension, fileBytes, preferredLevel }, message => webview.postMessage({ fileId, ...message }), signal);
            }
        };

        const reload = () => {
            filePromise = readFile();
            webview.postMessage({ type: 'fileChanged' });
        };

        let reloadTimer;

        const reloadWhenChanged = changedUri => {
            if (changedUri.toString() === uri.toString()) {
                clearTimeout(reloadTimer);
                reloadTimer = setTimeout(reload, ReloadDelayMilliseconds);
            }
        };

        const directoryUri = vscode.Uri.joinPath(uri, '..');
        const watcher = vscode.workspace.createFileSystemWatcher(new vscode.RelativePattern(directoryUri, '*'));
        watcher.onDidChange(reloadWhenChanged);
        watcher.onDidCreate(reloadWhenChanged);
        webviewPanel.onDidDispose(() => {
            abortController.abort();
            clearTimeout(reloadTimer);
            watcher.dispose();
        });

        webview.options = {
            enableScripts: true,
            localResourceRoots: [this._mediaUri],
        };
        webview.onDidReceiveMessage(sendImage);
        webview.html = this._getHtml(webview);
    }

    _getHtml(webview) {
        const scriptUri = webview.asWebviewUri(vscode.Uri.joinPath(this._mediaUri, 'imagePreview.js'));
        const styleUri = webview.asWebviewUri(vscode.Uri.joinPath(this._mediaUri, 'imagePreview.css'));
        const contentSecurityPolicy = [
            `default-src 'none'`,
            `script-src ${webview.cspSource}`,
            `style-src ${webview.cspSource}`,
        ].join('; ');

        return `<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta http-equiv="Content-Security-Policy" content="${contentSecurityPolicy}">
    <link rel="stylesheet" href="${styleUri}">
    <title>BLP Viewer</title>
</head>
<body>
    <div id="toolbar" hidden>
        <div id="level">
            <span id="level-label">Mipmap</span>
            <div id="level-dropdown">
                <button id="level-button" aria-haspopup="listbox" aria-expanded="false" aria-labelledby="level-label level-button"></button>
                <ul id="level-list" role="listbox" aria-labelledby="level-label" hidden></ul>
            </div>
        </div>
        <label><input id="alpha" type="checkbox"> Alpha</label>
        <button id="zoom-out" title="Zoom out">−</button>
        <span id="zoom"></span>
        <button id="zoom-in" title="Zoom in">+</button>
        <button id="zoom-fit">Fit</button>
        <span id="details"></span>
    </div>
    <div id="error" role="alert" hidden></div>
    <div id="viewport" hidden><canvas id="canvas"></canvas></div>
    <script type="module" src="${scriptUri}"></script>
</body>
</html>`;
    }
}

function activate(context) {
    const imageDecoder = new ImageDecoder(context.extensionUri);

    context.subscriptions.push(
        imageDecoder,
        vscode.window.registerCustomEditorProvider(
            ImagePreviewProvider.ViewType,
            new ImagePreviewProvider(context.extensionUri, imageDecoder),
            {
                supportsMultipleEditorsPerDocument: true,
                webviewOptions: { retainContextWhenHidden: true },
            },
        ),
    );
}

module.exports = { activate };
