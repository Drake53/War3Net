import assert from 'node:assert/strict';
import { fork } from 'node:child_process';
import { createHash } from 'node:crypto';
import { on, once } from 'node:events';
import { readFile } from 'node:fs/promises';
import { after, before, test } from 'node:test';
import { fileURLToPath } from 'node:url';

const HostUrl = new URL('../src/decoderHost.js', import.meta.url);
const FrameworkUrl = new URL('../wasm/wwwroot/_framework', import.meta.url);
const TestDataUrl = new URL('../../tests/War3Net.TestTools.UnitTesting/TestData/Blp/', import.meta.url);
const ColorHash = '4B5A4A9DB32D37EFEE97AF2FE26BE62D9A819AAA3B39717C199214C6C0CB455A';
const MapHash = 'AE79440EB62C1ECD2E1FFB0E1983721EB662A4AD75306375A036841D19411AF9';

const BlpImages = [
    { fileName: 'colorJpg75Mip8Blp1.blp', size: 128, details: 'BLP1 JPEG', hash: ColorHash },
    { fileName: 'colorPalettedMip8Blp1.blp', size: 128, details: 'BLP1 Paletted', hash: ColorHash },
    { fileName: 'colorDxtMip8Blp2.blp', size: 128, details: 'BLP2 DXT', hash: ColorHash },
    { fileName: 'colorPalettedMip8Blp2.blp', size: 128, details: 'BLP2 Paletted', hash: ColorHash },
    { fileName: 'map101.blp', size: 256, details: 'BLP1 JPEG', hash: MapHash },
];

let host;
let lastRequestId = 0;

before(() => {
    host = fork(fileURLToPath(HostUrl), { serialization: 'advanced' });
    host.send({ frameworkUrl: FrameworkUrl.href });
});

after(() => host.kill());

async function readBlp(fileName) {
    return new Uint8Array(await readFile(new URL(fileName, TestDataUrl)));
}

async function decode(fileBytes, preferredLevel = 0) {
    const requestId = ++lastRequestId;
    const replies = on(host, 'message');
    host.send({ requestId, extension: '.blp', fileBytes, preferredLevel });

    const image = { levels: [], decodingOrder: [] };
    for await (const [{ requestId: repliedRequestId, message }] of replies) {
        if (repliedRequestId !== requestId) {
            continue;
        }

        switch (message.type) {
            case 'info':
                Object.assign(image, message.info);
                break;
            case 'level':
                image.levels[message.level] = message.result;
                image.decodingOrder.push(message.level);
                break;
            case 'done':
                return image;
            case 'error':
                throw new Error(message.errorMessage);
        }
    }
}

function hashAsBgra(rgbaPixels) {
    const bgraPixels = Buffer.from(rgbaPixels);
    for (let i = 0; i < bgraPixels.length; i += 4) {
        bgraPixels[i] = rgbaPixels[i + 2];
        bgraPixels[i + 2] = rgbaPixels[i];
    }

    return createHash('sha256').update(bgraPixels).digest('hex').toUpperCase();
}

for (const { fileName, size, details, hash } of BlpImages) {
    test(`decodes every level of ${fileName}`, async () => {
        const image = await decode(await readBlp(fileName));

        assert.equal(image.details, details);
        assert.equal(image.levels[0].pixels.constructor, Uint8Array);
        assert.equal(hashAsBgra(image.levels[0].pixels), hash);

        for (const [level, { width, height, pixels }] of image.levels.entries()) {
            assert.equal(width, size >> level);
            assert.equal(height, size >> level);
            assert.equal(pixels.length, width * height * 4);
        }
    });
}

test('renders images without an alpha channel as opaque', async () => {
    const fileBytes = await readBlp('VillageFallStonePath.blp');
    new DataView(fileBytes.buffer).setUint32(8, 0, true);

    const { hasAlpha, levels } = await decode(fileBytes);

    assert.equal(hasAlpha, false);
    assert.ok(levels[0].pixels.every((value, index) => index % 4 !== 3 || value === 255));
});

test('keeps the alpha channel of images with a nonstandard alpha depth', async () => {
    const { hasAlpha, levels } = await decode(await readBlp('VillageFallStonePath.blp'));

    assert.equal(hasAlpha, true);
    assert.ok(levels[0].pixels.some((value, index) => index % 4 === 3 && value !== 255));
});

test('keeps the readable levels when another level is corrupt', async () => {
    const fileBytes = await readBlp('colorJpg75Mip8Blp1.blp');
    new DataView(fileBytes.buffer).setUint32(28 + (16 * 4), 0, true);

    const { levels } = await decode(fileBytes);

    assert.ok(levels[0].errorMessage);
    assert.equal(levels[1].width, 64);
});

for (const { preferredLevel, expectedOrder } of [
    { preferredLevel: 2, expectedOrder: [2, 0, 1, 3, 4, 5, 6, 7] },
    { preferredLevel: 100, expectedOrder: [0, 1, 2, 3, 4, 5, 6, 7] },
]) {
    test(`decodes level ${expectedOrder[0]} first when level ${preferredLevel} is preferred`, async () => {
        const { decodingOrder } = await decode(await readBlp('colorDxtMip8Blp2.blp'), preferredLevel);

        assert.deepEqual(decodingOrder, expectedOrder);
    });
}

test('stops decoding a cancelled request', async context => {
    const fileBytes = await readBlp('colorJpg75Mip8Blp1.blp');
    const requestId = ++lastRequestId;
    const messageTypes = [];
    const collectMessageType = reply => {
        if (reply.requestId === requestId) {
            messageTypes.push(reply.message.type);
        }
    };

    host.on('message', collectMessageType);
    context.after(() => host.off('message', collectMessageType));

    host.send({ requestId, extension: '.blp', fileBytes, preferredLevel: 0 });
    host.send({ cancelledRequestId: requestId });
    const { levels } = await decode(fileBytes);

    assert.equal(levels.length, 8);
    assert.ok(!messageTypes.includes('done'));
});

test('keeps working after a file that is not an image', async () => {
    await assert.rejects(decode(new Uint8Array(1024)));

    const { levels } = await decode(await readBlp('map101.blp'));
    assert.equal(levels[0].width, 256);
});

test('keeps working after a file that exhausts the memory', async () => {
    const fileBytes = await readBlp('colorPalettedMip8Blp1.blp');
    const view = new DataView(fileBytes.buffer);
    view.setUint32(12, 23000, true);
    view.setUint32(16, 23000, true);

    const corruptImage = await decode(fileBytes);
    assert.ok(corruptImage.levels[0].errorMessage);

    const { levels } = await decode(await readBlp('map101.blp'));
    assert.equal(levels[0].width, 256);
});

test('reports a runtime that fails to start as fatal', async context => {
    const brokenHost = fork(fileURLToPath(HostUrl), { serialization: 'advanced' });
    context.after(() => brokenHost.kill());

    const reply = once(brokenHost, 'message');
    brokenHost.send({ frameworkUrl: new URL('missing-framework', import.meta.url).href });
    brokenHost.send({ requestId: 1, extension: '.blp', fileBytes: new Uint8Array(), preferredLevel: 0 });

    const [{ message, isFatal }] = await reply;
    assert.equal(message.type, 'error');
    assert.equal(isFatal, true);
});