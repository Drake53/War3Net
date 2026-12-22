# War3Net v7.0.0 — BLP Without the Baggage

*Released: December 22, 2026*

**War3Net v7.0.0** replaces the external dependencies of `War3Net.Drawing.Blp` with our own JPEG codec, and brings BLP textures to VS Code.

---

## What's New

### War3Net Toolkit for VS Code

The new [War3Net Toolkit](https://marketplace.visualstudio.com/items?itemName=Drake53.war3net) extension previews BLP1 and BLP2 textures, including mipmaps, on desktop and web. Files are decoded locally by War3Net, compiled to WebAssembly.

### A Dedicated JPEG Codec

The new `War3Net.Drawing.Jpeg` package handles the JPEG data embedded in BLP files, replacing WPF, JpegLibrary, and SixLabors.

### Other Changes

- **.NET 10.0** — Supported alongside .NET 6.0
- **`BlpFile`** — New `FileFormatVersion`, `IsJpeg`, `ColorEncoding`, and `AlphaDepth` properties
- **Bugfix** — Swapped red and blue channels in BLP2 textures with color encoding 3
- **Bugfix** — Zero-sized images for the smallest mipmaps of non-JPEG textures
- **Bugfix** — Exception on MPQ hash table entries that point past the block table

See the [changelogs](https://github.com/Drake53/War3Net/tree/master/docs/changelogs) for the full list of changes.

---

## Migration

v7 includes breaking changes in `War3Net.Drawing.Blp`:
- `BlpFile.GetBitmapSource` was removed; use `BlpFile.GetPixels` instead
- `BlpFile.GetPixels` now respects `bgra: false` for JPEG textures; remove any workaround that swaps the channels yourself

`BlpEncoder` output also differs from v6 at the same `JpegQuality`.

There is also a breaking change in `War3Net.Build.Core`:
- `GameBuild` no longer has a public constructor; use `GameBuildsProvider` to get instances

---

Questions or feedback? [Open an issue](https://github.com/Drake53/War3Net/issues).
