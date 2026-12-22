const ZoomLevels = [1 / 16, 1 / 8, 1 / 4, 1 / 2, 1, 2, 4, 8, 16, 32, 64];

export const MinimumZoom = ZoomLevels.at(0);
export const MaximumZoom = ZoomLevels.at(-1);

export function getNextZoomLevel(zoom) {
    return ZoomLevels.find(level => level > zoom) ?? zoom;
}

export function getPreviousZoomLevel(zoom) {
    return ZoomLevels.findLast(level => level < zoom) ?? zoom;
}

function getMargin({ viewportSize, contentSize }) {
    return Math.max(0, (viewportSize - contentSize) / 2);
}

export function getZoomedScrollOffset(before, after, anchor) {
    const anchorBefore = anchor ?? before.viewportSize / 2;
    const anchorAfter = anchor ?? after.viewportSize / 2;
    const contentFraction = (before.scrollOffset + anchorBefore - getMargin(before)) / before.contentSize;

    return getMargin(after) + (contentFraction * after.contentSize) - anchorAfter;
}
