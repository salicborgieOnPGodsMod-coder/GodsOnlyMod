using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class DreadnoughtLabBiome : ModBiome
    {
        private const int LabTileThreshold = 35;

        public override int Music => MusicID.OtherworldlyUnderground;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG8";
        public override Color? BackgroundColor => new Color(28, 55, 75);

        public override bool IsBiomeActive(Player player) =>
            NPC.downedMoonlord &&
            player.ZoneDesert &&
            (player.ZoneRockLayerHeight || player.ZoneDirtLayerHeight) &&
            ModContent.GetInstance<DreadnoughtLabTileCount>().LabBlockCount >= LabTileThreshold;
    }

    public class DreadnoughtLabTileCount : ModSystem
    {
        public int LabBlockCount { get; private set; }

        public override void TileCountsAvailable(System.ReadOnlySpan<int> tileCounts)
        {
            LabBlockCount = tileCounts[ModContent.TileType<DreadnoughtLabBlock>()];
        }
    }
}
