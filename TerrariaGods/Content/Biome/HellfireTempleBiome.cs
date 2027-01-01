using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class HellfireTempleBiome : ModBiome
    {
        public override int Music => MusicID.OtherworldlyUnderworld;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG11";
        public override Color? BackgroundColor => new Color(123, 49, 75);

        public override bool IsBiomeActive(Player player) =>
            player.ZoneUnderworldHeight &&
            ModContent.GetInstance<HellfireTempleTileCount>().BrickCount >= 35;

        public override void OnInBiome(Player player)
        {
            if (!Main.rand.NextBool(4))
                return;

            Vector2 position = player.Center + Main.rand.NextVector2Circular(500f, 300f);
            Dust spark = Dust.NewDustPerfect(position, DustID.Shadowflame, new Vector2(0f, -1f), 100, new Color(255, 110, 75), 1.25f);
            spark.noGravity = true;
        }
    }

    public class HellfireTempleTileCount : ModSystem
    {
        public int BrickCount { get; private set; }

        public override void TileCountsAvailable(System.ReadOnlySpan<int> tileCounts)
        {
            BrickCount = tileCounts[ModContent.TileType<HellfireTempleBrickTile>()];
        }
    }
}
