namespace War3Net.Toolkit.Wasm
{
    internal static partial class ImageInterop
    {
        [JSExport]
        [return: JSMarshalAs<JSType.Any>]
        internal static object Open(
            string extension,
            byte[] fileBytes,
            JSObject result)
        {
            var image = ImageFormats.OpenByExtension[extension](fileBytes);

            result.SetProperty("levelCount", image.LevelCount);
            result.SetProperty("hasAlpha", image.HasAlpha);
            result.SetProperty("details", image.Details);

            return image;
        }

        [JSExport]
        internal static void DecodeLevel(
            [JSMarshalAs<JSType.Any>] object image,
            int level,
            JSObject result)
        {
            var imageLevel = ((IImage)image).DecodeLevel(level);

            result.SetProperty("width", imageLevel.Width);
            result.SetProperty("height", imageLevel.Height);
            result.SetProperty("pixels", imageLevel.RgbaPixels);
        }

        [JSExport]
        internal static void Close([JSMarshalAs<JSType.Any>] object image)
        {
            ((IImage)image).Dispose();
        }
    }
}