using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public static class OptionalModMusic
    {
        public static int GetTrack(string musicPath)
        {
            return MusicLoader.GetMusicSlot(ModContent.GetInstance<GodsOnlyMod>(), musicPath);
        }
    }
}
