import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import { test } from 'node:test';
import { ImageDecoder } from '../src/imageDecoder.js';

const HostUrl = new URL('../src/decoderHost.js', import.meta.url);
const FrameworkUrl = new URL('../wasm/wwwroot/_framework', import.meta.url);
const MissingFrameworkUrl = new URL('missing-framework', import.meta.url);
const ImageUrl = new URL('../../tests/War3Net.TestTools.UnitTesting/TestData/Blp/colorDxtMip8Blp2.blp', import.meta.url);

const CrashingRequest = { frameworkUrl: MissingFrameworkUrl.href };

function createDecoder(context, frameworkUrl) {
    const imageDecoder = new ImageDecoder(HostUrl, frameworkUrl);
    context.after(() => imageDecoder.dispose());

    return imageDecoder;
}

async function readRequest() {
    return { extension: '.blp', fileBytes: new Uint8Array(await readFile(ImageUrl)), preferredLevel: 0 };
}

function decode(imageDecoder, request) {
    return new Promise((resolve, reject) => {
        const levels = [];
        imageDecoder.decode(request, ({ type, level, result, errorMessage }) => {
            switch (type) {
                case 'level':
                    levels[level] = result;
                    break;
                case 'done':
                    resolve(levels);
                    break;
                case 'error':
                    reject(new Error(errorMessage));
                    break;
            }
        }, new AbortController().signal);
    });
}

test('completes the other requests when a request crashes the decoder', { timeout: 60000 }, async context => {
    const imageDecoder = createDecoder(context, FrameworkUrl);
    const request = await readRequest();

    const [first, second, crashing] = await Promise.allSettled([
        decode(imageDecoder, request),
        decode(imageDecoder, request),
        decode(imageDecoder, CrashingRequest),
    ]);

    assert.equal(first.reason, undefined);
    assert.equal(first.value.length, 8);
    assert.equal(second.reason, undefined);
    assert.equal(second.value.length, 8);
    assert.match(crashing.reason.message, /stopped unexpectedly/);
});

test('fails every request when the runtime cannot start', { timeout: 60000 }, async context => {
    const imageDecoder = createDecoder(context, MissingFrameworkUrl);
    const request = await readRequest();

    const results = await Promise.allSettled([
        decode(imageDecoder, request),
        decode(imageDecoder, request),
        decode(imageDecoder, request),
    ]);

    assert.ok(results.every(({ status }) => status === 'rejected'));
});
