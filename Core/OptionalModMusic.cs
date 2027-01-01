using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public static class OptionalModMusic
    {
        public static int GetTrack(string musicPath)
        {
            if (!ModLoader.TryGetMod("GodsOnlyMusic", out Mod musicMod))
                return 0;

            return MusicLoader.GetMusicSlot(musicMod, musicPath);
        }
    }
}
