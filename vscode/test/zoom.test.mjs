import assert from 'node:assert/strict';
import { test } from 'node:test';
import { getNextZoomLevel, getPreviousZoomLevel, getZoomedScrollOffset } from '../media/zoom.js';

for (const { zoom, previous, next } of [
    { zoom: 0.03, previous: 0.03, next: 0.0625 },
    { zoom: 0.0625, previous: 0.0625, next: 0.125 },
    { zoom: 0.37, previous: 0.25, next: 0.5 },
    { zoom: 0.74, previous: 0.5, next: 1 },
    { zoom: 1, previous: 0.5, next: 2 },
    { zoom: 1.48, previous: 1, next: 2 },
    { zoom: 64, previous: 32, next: 64 },
]) {
    test(`steps from ${zoom} to the adjacent zoom levels`, () => {
        assert.equal(getPreviousZoomLevel(zoom), previous);
        assert.equal(getNextZoomLevel(zoom), next);
    });
}

for (const { description, before, after, anchor, expected } of [
    {
        description: 'centers content that starts to overflow',
        before: { scrollOffset: 0, viewportSize: 800, contentSize: 600 },
        after: { scrollOffset: 0, viewportSize: 800, contentSize: 1200 },
        expected: 200,
    },
    {
        description: 'centers content when a scrollbar appears',
        before: { scrollOffset: 0, viewportSize: 800, contentSize: 800 },
        after: { scrollOffset: 0, viewportSize: 780, contentSize: 1600 },
        expected: 410,
    },
    {
        description: 'keeps the visible center when zooming in on scrolled content',
        before: { scrollOffset: 100, viewportSize: 800, contentSize: 1600 },
        after: { scrollOffset: 100, viewportSize: 800, contentSize: 3200 },
        expected: 600,
    },
    {
        description: 'keeps the visible center when zooming out of scrolled content',
        before: { scrollOffset: 600, viewportSize: 800, contentSize: 3200 },
        after: { scrollOffset: 600, viewportSize: 800, contentSize: 1600 },
        expected: 100,
    },
    {
        description: 'keeps the content below the pointer in place',
        before: { scrollOffset: 0, viewportSize: 800, contentSize: 600 },
        after: { scrollOffset: 0, viewportSize: 800, contentSize: 1200 },
        anchor: 250,
        expected: 50,
    },
]) {
    test(description, () => {
        assert.equal(getZoomedScrollOffset(before, after, anchor), expected);
    });
}
