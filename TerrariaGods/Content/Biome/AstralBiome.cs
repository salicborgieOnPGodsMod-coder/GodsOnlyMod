using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class AstralBiome : ModBiome
    {
        private const int AstralOreTileThreshold = 40;

        public override int Music => MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/AstralDeusTheme");
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "GodsOnlyMod/TerrariaGods/Content/Biome/AstralBiomeBackground";
        public override Color? BackgroundColor => new Color(93, 60, 164);

        public override bool IsBiomeActive(Player player) =>
            DownedBossSystem.downedAstralDeus &&
            player.ZoneRockLayerHeight &&
            ModContent.GetInstance<AstralBiomeTileCount>().AstralOreCount >= AstralOreTileThreshold;

        public override void OnInBiome(Player player)
        {
            if (!Main.rand.NextBool(3))
                return;

            Vector2 position = player.Center + Main.rand.NextVector2Circular(700f, 450f);
            Dust mote = Dust.NewDustPerfect(position, DustID.PurpleCrystalShard, new Vector2(0f, -0.8f), 120, new Color(180, 135, 255), 1.2f);
            mote.noGravity = true;
        }
    }

    public class AstralBiomeTileCount : ModSystem
    {
        public int AstralOreCount { get; private set; }

        public override void TileCountsAvailable(System.ReadOnlySpan<int> tileCounts)
        {
            AstralOreCount = tileCounts[ModContent.TileType<AstralOreTile>()];
        }
    }
}
