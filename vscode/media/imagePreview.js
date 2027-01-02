import { encodePng } from './png.js';
import { getNextZoomLevel, getPreviousZoomLevel, getZoomedScrollOffset, MaximumZoom, MinimumZoom } from './zoom.js';

const MaximumWheelDelta = 25;
const PinchDeltaScale = 100;
const FocusTimeoutMilliseconds = 1000;

const vscode = acquireVsCodeApi();

const toolbar = document.getElementById('toolbar');
const viewport = document.getElementById('viewport');
const canvas = document.getElementById('canvas');
const errorBanner = document.getElementById('error');
const levelButton = document.getElementById('level-button');
const levelList = document.getElementById('level-list');
const alphaCheckbox = document.getElementById('alpha');
const zoomLabel = document.getElementById('zoom');
const details = document.getElementById('details');

const state = { level: 0, zoom: null, showAlpha: true, ...vscode.getState() };

let image = null;
let incomingImage = null;
let latestFileId = 0;
let panPosition = null;

function updateState(changes) {
    Object.assign(state, changes);
    vscode.setState(state);
}

function getFitZoom() {
    const { width, height } = image.levels[state.level];

    return Math.min(1, viewport.clientWidth / width, viewport.clientHeight / height);
}

function getZoom() {
    return state.zoom ?? getFitZoom();
}

function applyZoom() {
    const { width, height } = image.levels[state.level];
    const zoom = getZoom();
    canvas.style.width = `${width * zoom}px`;
    canvas.style.height = `${height * zoom}px`;
    canvas.classList.toggle('pixelated', zoom > 1);
    canvas.classList.toggle('pannable', viewport.scrollWidth > viewport.clientWidth || viewport.scrollHeight > viewport.clientHeight);
    zoomLabel.textContent = `${Math.round(zoom * 100)}%`;
}

function measureAxes() {
    const { width, height } = canvas.getBoundingClientRect();

    return {
        horizontal: { scrollOffset: viewport.scrollLeft, viewportSize: viewport.clientWidth, contentSize: width },
        vertical: { scrollOffset: viewport.scrollTop, viewportSize: viewport.clientHeight, contentSize: height },
    };
}

function zoomTo(zoom, anchor) {
    const before = measureAxes();

    updateState({ zoom });
    applyZoom();

    const after = measureAxes();
    viewport.scrollLeft = getZoomedScrollOffset(before.horizontal, after.horizontal, anchor?.x);
    viewport.scrollTop = getZoomedScrollOffset(before.vertical, after.vertical, anchor?.y);
}

function zoomAt(event, factor) {
    const { left, top } = viewport.getBoundingClientRect();
    const zoom = Math.min(MaximumZoom, Math.max(MinimumZoom, getZoom() * factor));

    zoomTo(zoom, { x: event.clientX - left, y: event.clientY - top });
}

function getVisibleImage() {
    const { width, height, pixels } = image.levels[state.level];
    const visiblePixels = new Uint8ClampedArray(pixels);
    if (!state.showAlpha) {
        for (let i = 3; i < visiblePixels.length; i += 4) {
            visiblePixels[i] = 255;
        }
    }

    return { width, height, pixels: visiblePixels };
}

function draw() {
    const { width, height, pixels } = getVisibleImage();

    canvas.width = width;
    canvas.height = height;
    canvas.getContext('2d').putImageData(new ImageData(pixels, width, height), 0, 0);
}

async function copyImage() {
    if (!document.hasFocus()) {
        const focusedOrTimedOut = new Promise(resolve => {
            window.addEventListener('focus', resolve, { once: true });
            setTimeout(resolve, FocusTimeoutMilliseconds);
        });
        window.focus();
        await focusedOrTimedOut;
    }

    try {
        await navigator.clipboard.write([new ClipboardItem({ 'image/png': encodePng(getVisibleImage()) })]);
    } catch (error) {
        vscode.postMessage({ type: 'copyFailed', errorMessage: error.message });
    }
}

async function saveImage() {
    const png = await encodePng(getVisibleImage());
    vscode.postMessage({ type: 'saveImage', pngBytes: new Uint8Array(await png.arrayBuffer()) });
}

function getLevelText(decodedLevel, level) {
    if (!decodedLevel) {
        return String(level);
    }

    return decodedLevel.pixels ? `${level}: ${decodedLevel.width} × ${decodedLevel.height}` : `${level}: unreadable`;
}

function createLevelOption(level) {
    const option = document.createElement('li');
    option.setAttribute('role', 'option');
    option.addEventListener('click', () => showLevel(level));

    return option;
}

function updateLevelOptions() {
    for (const [level, option] of [...levelList.children].entries()) {
        option.textContent = getLevelText(image.levels[level], level);
        option.setAttribute('aria-disabled', String(!image.levels[level]?.pixels));
    }
}

function setLevelListOpen(isOpen) {
    levelList.hidden = !isOpen;
    levelButton.setAttribute('aria-expanded', String(isOpen));
}

function showLevel(level) {
    updateState({ level });
    levelButton.textContent = getLevelText(image.levels[level], level);
    for (const [optionLevel, option] of [...levelList.children].entries()) {
        option.setAttribute('aria-selected', String(optionLevel === level));
    }

    draw();
    applyZoom();
}

function showAdjacentLevel(direction) {
    let level = state.level + direction;
    while (image.levels[level] !== undefined && !image.levels[level]?.pixels) {
        level += direction;
    }

    if (image.levels[level] !== undefined) {
        showLevel(level);
    }
}

function showImage(newImage) {
    image = newImage;

    levelList.replaceChildren(...image.levels.map((_, level) => createLevelOption(level)));
    updateLevelOptions();
    levelButton.disabled = image.levels.length === 1;
    alphaCheckbox.checked = state.showAlpha;
    alphaCheckbox.disabled = !image.hasAlpha;
    details.textContent = image.details;

    errorBanner.hidden = true;
    toolbar.hidden = false;
    viewport.hidden = false;

    showLevel(image.levels[state.level]?.pixels ? state.level : image.levels.findIndex(decodedLevel => decodedLevel?.pixels));
}

function addLevel(level, result) {
    incomingImage.levels[level] = result;

    if (incomingImage === image) {
        updateLevelOptions();
    } else if (result.pixels) {
        showImage(incomingImage);
    }
}

function showError(errorMessage) {
    errorBanner.textContent = `Unable to display this image: ${errorMessage}`;
    errorBanner.hidden = false;
}

function requestImage() {
    latestFileId++;
    vscode.postMessage({ type: 'requestImage', fileId: latestFileId, preferredLevel: state.level });
}

function handleDecoderMessage({ type, info, level, result, errorMessage }) {
    switch (type) {
        case 'info':
            incomingImage = { ...info, levels: new Array(info.levelCount).fill(null) };
            break;
        case 'level':
            addLevel(level, result);
            break;
        case 'done':
            if (incomingImage !== image) {
                showError(incomingImage.levels[0].errorMessage);
            }

            break;
        case 'error':
            showError(errorMessage);
            break;
    }
}

levelButton.addEventListener('click', event => {
    event.stopPropagation();
    setLevelListOpen(levelList.hidden);
});

levelButton.addEventListener('keydown', event => {
    switch (event.key) {
        case 'Escape':
            setLevelListOpen(false);
            break;
        case 'ArrowDown':
            event.preventDefault();
            showAdjacentLevel(1);
            break;
        case 'ArrowUp':
            event.preventDefault();
            showAdjacentLevel(-1);
            break;
    }
});

document.addEventListener('click', () => setLevelListOpen(false));
window.addEventListener('blur', () => setLevelListOpen(false));

alphaCheckbox.addEventListener('change', () => {
    updateState({ showAlpha: alphaCheckbox.checked });
    draw();
});

document.getElementById('zoom-in').addEventListener('click', () => zoomTo(getNextZoomLevel(getZoom())));
document.getElementById('zoom-out').addEventListener('click', () => zoomTo(getPreviousZoomLevel(getZoom())));
document.getElementById('zoom-fit').addEventListener('click', () => {
    updateState({ zoom: null });
    applyZoom();
});

viewport.addEventListener('wheel', event => {
    if (event.ctrlKey || event.metaKey) {
        event.preventDefault();
        const delta = Math.min(MaximumWheelDelta, Math.max(-MaximumWheelDelta, event.deltaY));
        zoomAt(event, Math.exp(-delta / PinchDeltaScale));
    }
}, { passive: false });

canvas.addEventListener('pointerdown', event => {
    if (event.button === 0 && event.pointerType === 'mouse') {
        canvas.setPointerCapture(event.pointerId);
        panPosition = { x: event.clientX, y: event.clientY };
    }
});

canvas.addEventListener('pointermove', event => {
    if (canvas.hasPointerCapture(event.pointerId)) {
        viewport.scrollLeft += panPosition.x - event.clientX;
        viewport.scrollTop += panPosition.y - event.clientY;
        panPosition = { x: event.clientX, y: event.clientY };
    }
});

window.addEventListener('resize', () => {
    if (image) {
        applyZoom();
    }
});

window.addEventListener('message', ({ data }) => {
    switch (data.type) {
        case 'fileChanged':
            requestImage();
            break;
        case 'copyImage':
            copyImage();
            break;
        case 'saveImage':
            saveImage();
            break;
        default:
            if (data.fileId === latestFileId) {
                handleDecoderMessage(data);
            }

            break;
    }
});

requestImage();
