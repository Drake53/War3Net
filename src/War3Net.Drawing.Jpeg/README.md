# War3Net.Drawing.Jpeg

## About

War3Net.Drawing.Jpeg is a .NET library for reading and writing the JPEG images stored inside BLP texture files. It is not intended as a general-purpose JPEG library. It is part of the [War3Net](https://github.com/Drake53/War3Net) modding library for Warcraft III.

## Key Features

* Decode JPEG images to pixel data
* Encode pixel data to JPEG images
* Support for images with one to four channels, including the BGRA images used by BLP files
* Pixel data is returned exactly as stored, without color conversion
* Configurable quality when encoding
* Hardware acceleration on supported processors
* No external dependencies

## How to Use

### Decode a JPEG image

```csharp
using War3Net.Drawing.Jpeg;

byte[] jpegData = File.ReadAllBytes("image.jpg");
var decoder = new JpegDecoder(jpegData);

// Get image dimensions
int width = decoder.Width;
int height = decoder.Height;
int componentCount = decoder.ComponentCount;

// Extract pixel data (componentCount bytes per pixel)
byte[] pixels = decoder.Decode();
```

### Decode into an existing buffer

```csharp
using War3Net.Drawing.Jpeg;

byte[] jpegData = File.ReadAllBytes("image.jpg");
var decoder = new JpegDecoder(jpegData);

// Reuse a buffer instead of allocating a new array
byte[] buffer = new byte[decoder.Width * decoder.Height * decoder.ComponentCount];
decoder.Decode(buffer);
```

### Encode pixel data to a JPEG image

```csharp
using War3Net.Drawing.Jpeg;

// Prepare BGRA pixel data (4 bytes per pixel)
int width = 256;
int height = 256;
byte[] bgraPixels = new byte[width * height * 4];
// ... populate pixel data ...

// Configure encoding options
var options = new JpegEncoderOptions
{
    Quality = 85,
};

// Encode to JPEG
var encoder = new JpegEncoder(options);
byte[] jpegData = encoder.Encode(bgraPixels, width, height, componentCount: 4);
```

## Main Types

The main types provided by this library are:

* `War3Net.Drawing.Jpeg.JpegDecoder` - Decodes JPEG images to pixel data
* `War3Net.Drawing.Jpeg.JpegEncoder` - Encodes pixel data to JPEG images
* `War3Net.Drawing.Jpeg.JpegEncoderOptions` - Configuration options for JPEG encoding

## Related Packages

* [War3Net.Drawing.Blp](https://www.nuget.org/packages/War3Net.Drawing.Blp) - Read and write BLP texture files

## Feedback and Contributing

War3Net.Drawing.Jpeg is released as open source under the [MIT license](https://github.com/Drake53/War3Net/blob/master/LICENSE). Bug reports and contributions are welcome at [the GitHub repository](https://github.com/Drake53/War3Net).

* [File an issue](https://github.com/Drake53/War3Net/issues)
* [Submit a pull request](https://github.com/Drake53/War3Net/pulls)

## Disclaimer

This README was generated with the assistance of AI and may contain inaccuracies. Please verify the information and consult the source code for authoritative details.