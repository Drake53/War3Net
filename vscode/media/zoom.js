function getMargin({ viewportSize, contentSize }) {
    return Math.max(0, (viewportSize - contentSize) / 2);
}

export function getZoomedScrollOffset(before, after, anchor) {
    const anchorBefore = anchor ?? before.viewportSize / 2;
    const anchorAfter = anchor ?? after.viewportSize / 2;
    const contentFraction = (before.scrollOffset + anchorBefore - getMargin(before)) / before.contentSize;

    return getMargin(after) + (contentFraction * after.contentSize) - anchorAfter;
}
