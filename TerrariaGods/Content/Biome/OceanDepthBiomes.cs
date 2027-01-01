using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class MarianaTrenchBiome : ModBiome
    {
        public override int Music => MusicID.OtherworldlyUnderworld;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG11";
        public override Color? BackgroundColor => new Color(15, 54, 92);

        public override bool IsBiomeActive(Player player)
        {
            int playerTileX = (int)(player.Center.X / 16f);
            return player.ZoneBeach && player.ZoneRockLayerHeight && playerTileX < Main.maxTilesX / 2
                && ModContent.GetInstance<OceanDepthTileCountSystem>().MarianaTrenchStoneCount >= 60;
        }
    }

    public class VoidDepthsBiome : ModBiome
    {
        public override int Music => MusicID.OtherworldlyUnderworld;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG11";
        public override Color? BackgroundColor => new Color(31, 17, 70);

        public override bool IsBiomeActive(Player player)
        {
            if (!NPC.downedMoonlord)
                return false;

            int playerTileX = (int)(player.Center.X / 16f);
            return player.ZoneBeach && (player.ZoneRockLayerHeight || player.ZoneUnderworldHeight) && playerTileX >= Main.maxTilesX / 2
                && ModContent.GetInstance<OceanDepthTileCountSystem>().VoidDepthStoneCount >= 60;
        }
    }

    public class OceanDepthTileCountSystem : ModSystem
    {
        public int MarianaTrenchStoneCount { get; private set; }
        public int VoidDepthStoneCount { get; private set; }

        public override void TileCountsAvailable(System.ReadOnlySpan<int> tileCounts)
        {
            MarianaTrenchStoneCount = tileCounts[ModContent.TileType<MarianaTrenchStoneTile>()];
            VoidDepthStoneCount = tileCounts[ModContent.TileType<VoidDepthStoneTile>()];
        }
    }
}
