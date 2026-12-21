namespace War3Net.Build.Common
{
    public class GameBuild
    {
        internal GameBuild(JsonElement jsonElement)
        {
            var releaseDate = jsonElement.GetProperty(nameof(ReleaseDate));
            var gamePatch = jsonElement.GetProperty(nameof(GamePatch));
            var editorVersion = jsonElement.GetProperty(nameof(EditorVersion));

            GameExpansion = jsonElement.GetInt32Raw<GameExpansion>(nameof(GameExpansion));
            GameReleaseType = jsonElement.GetInt32Raw<GameReleaseType>(nameof(GameReleaseType));
            ReleaseDate = releaseDate.ValueKind == JsonValueKind.Null ? null : releaseDate.GetDateTime();
            GamePatch = gamePatch.ValueKind == JsonValueKind.Null ? null : gamePatch.GetInt32Raw<GamePatch>();
            Version = jsonElement.GetVersion(nameof(Version)) ?? throw new JsonException();
            EditorVersion = editorVersion.ValueKind == JsonValueKind.Null ? null : editorVersion.GetInt32Raw<EditorVersion>();
        }

        public GameExpansion GameExpansion { get; }

        public GameReleaseType GameReleaseType { get; }

        public DateTime? ReleaseDate { get; }

        public GamePatch? GamePatch { get; }

        public Version Version { get; }

        public EditorVersion? EditorVersion { get; }

        public override string ToString() => $"{GameExpansion} v{Version}";
    }
}