import assert from 'node:assert/strict';
import { test } from 'node:test';
import { crc32, inflateSync } from 'node:zlib';
import { encodePng } from '../media/png.js';

const Signature = Buffer.from('89504E470D0A1A0A', 'hex');

function readChunks(png) {
    assert.deepEqual(png.subarray(0, 8), Signature);

    const chunks = [];
    let offset = 8;
    while (offset < png.length) {
        const dataEnd = offset + 8 + png.readUInt32BE(offset);
        assert.equal(png.readUInt32BE(dataEnd), crc32(png.subarray(offset + 4, dataEnd)));
        chunks.push({ type: png.toString('latin1', offset + 4, offset + 8), data: png.subarray(offset + 8, dataEnd) });
        offset = dataEnd + 4;
    }

    return chunks;
}

function decodePng(png) {
    const [header, imageData, end] = readChunks(png);
    assert.deepEqual([header.type, imageData.type, end.type], ['IHDR', 'IDAT', 'IEND']);
    assert.deepEqual([...header.data.subarray(8)], [8, 6, 0, 0, 0]);

    const width = header.data.readUInt32BE(0);
    const height = header.data.readUInt32BE(4);
    const scanlines = inflateSync(imageData.data);
    const rowLength = width * 4;
    const pixels = [];
    for (let y = 0; y < height; y++) {
        const rowStart = y * (rowLength + 1);
        assert.equal(scanlines[rowStart], 0);
        pixels.push(...scanlines.subarray(rowStart + 1, rowStart + 1 + rowLength));
    }

    return { width, height, pixels };
}

for (const { width, height } of [
    { width: 1, height: 1 },
    { width: 3, height: 2 },
    { width: 1, height: 8 },
    { width: 300, height: 17 },
]) {
    test(`round-trips a ${width} × ${height} image, including the color of transparent pixels`, async () => {
        const pixels = Uint8ClampedArray.from({ length: width * height * 4 }, (_, index) => index % 4 === 3 ? (index >> 2) % 256 : (index * 37) % 256);

        const png = await encodePng({ width, height, pixels });

        assert.equal(png.type, 'image/png');
        assert.deepEqual(decodePng(Buffer.from(await png.arrayBuffer())), { width, height, pixels: [...pixels] });
    });
}
