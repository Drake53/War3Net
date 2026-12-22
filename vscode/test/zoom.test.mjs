import assert from 'node:assert/strict';
import { test } from 'node:test';
import { getZoomedScrollOffset } from '../media/zoom.js';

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
