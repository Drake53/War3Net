namespace War3Net.Toolkit.Wasm
{
    internal interface IImage : IDisposable
    {
        int LevelCount { get; }

        bool HasAlpha { get; }

        string Details { get; }

        ImageLevel DecodeLevel(int level);
    }
}