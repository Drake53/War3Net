const Signature = new Uint8Array([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
const BitDepth = 8;
const RgbaColorType = 6;
const BytesPerPixel = 4;
const CrcPolynomial = 0xEDB88320;

const CrcTable = Uint32Array.from({ length: 256 }, (_, index) => {
    let crc = index;
    for (let bit = 0; bit < 8; bit++) {
        crc = crc & 1 ? (crc >>> 1) ^ CrcPolynomial : crc >>> 1;
    }

    return crc;
});

function getCrc(bytes) {
    let crc = 0xFFFFFFFF;
    for (const byte of bytes) {
        crc = (crc >>> 8) ^ CrcTable[(crc ^ byte) & 0xFF];
    }

    return ~crc >>> 0;
}

function createChunk(type, data) {
    const chunk = new Uint8Array(data.length + 12);
    const view = new DataView(chunk.buffer);
    view.setUint32(0, data.length);
    chunk.set(new TextEncoder().encode(type), 4);
    chunk.set(data, 8);
    view.setUint32(data.length + 8, getCrc(chunk.subarray(4, data.length + 8)));

    return chunk;
}

function createHeader(width, height) {
    const header = new Uint8Array(13);
    const view = new DataView(header.buffer);
    view.setUint32(0, width);
    view.setUint32(4, height);
    view.setUint8(8, BitDepth);
    view.setUint8(9, RgbaColorType);

    return header;
}

function createScanlines(width, height, pixels) {
    const rowLength = width * BytesPerPixel;
    const scanlines = new Uint8Array((rowLength + 1) * height);
    for (let y = 0; y < height; y++) {
        scanlines.set(pixels.subarray(y * rowLength, (y + 1) * rowLength), (y * (rowLength + 1)) + 1);
    }

    return scanlines;
}

async function compress(bytes) {
    const compressedStream = new Blob([bytes]).stream().pipeThrough(new CompressionStream('deflate'));

    return new Uint8Array(await new Response(compressedStream).arrayBuffer());
}

export async function encodePng({ width, height, pixels }) {
    return new Blob([
        Signature,
        createChunk('IHDR', createHeader(width, height)),
        createChunk('IDAT', await compress(createScanlines(width, height, pixels))),
        createChunk('IEND', new Uint8Array()),
    ], { type: 'image/png' });
}
