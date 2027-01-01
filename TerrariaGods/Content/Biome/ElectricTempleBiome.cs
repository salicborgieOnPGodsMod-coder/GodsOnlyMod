using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class ElectricTempleBiome : ModBiome
    {
        public override int Music => ModLoader.TryGetMod("CalamityModMusic", out _)
            && MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/DraedonExoSelect")
            ? MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/DraedonExoSelect")
            : MusicID.OtherworldlyLunarBoss;

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG8";
        public override Color? BackgroundColor => new Color(80, 210, 255);

        public override bool IsBiomeActive(Player player) =>
            ModContent.GetInstance<ElectricTempleTileCount>().templeBrickCount >= 40;
    }

    public class ElectricTempleTileCount : ModSystem
    {
        public int templeBrickCount;

        public override void TileCountsAvailable(System.ReadOnlySpan<int> tileCounts)
        {
            templeBrickCount = tileCounts[ModContent.TileType<ElectricTempleBrickTile>()];
        }
    }

    public class AuricAndTempleWorldGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(p => p.Name.Equals("Shinies"));
            if (index != -1)
                tasks.Insert(index + 1, new AuricAndTemplePass("Electric Temple & Auric Tesla", 120f));
        }
    }

    public class AuricAndTemplePass : GenPass
    {
        public AuricAndTemplePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Constructing the Electric Temple & seeding Auric Tesla Ore...";
            if (Main.maxTilesX < 200 || Main.maxTilesY < 400)
                return;

            // 1. Seed Auric Tesla Ore deep underground when the world has a safe range.
            int auricOre = ModContent.TileType<AuricTeslaOreTile>();
            int minOreY = (int)Main.rockLayer + 100;
            int maxOreY = Main.maxTilesY - 120;
            if (minOreY < maxOreY && Main.maxTilesX > 160)
            {
                int veins = (int)(Main.maxTilesX * Main.maxTilesY * 0.00005);
                for (int k = 0; k < veins; k++)
                {
                    int x = WorldGen.genRand.Next(80, Main.maxTilesX - 80);
                    int y = WorldGen.genRand.Next(minOreY, maxOreY);
                    WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 7), WorldGen.genRand.Next(3, 6), auricOre);
                }
            }

            // 2. Build the Electric Temple chamber in the Caverns
            int brickType = ModContent.TileType<ElectricTempleBrickTile>();
            int xWander = System.Math.Min(250, Main.maxTilesX / 2 - 40);
            if (xWander < 0)
                xWander = 0;
            int centerX = Main.maxTilesX / 2 + WorldGen.genRand.Next(-xWander, xWander + 1);
            int centerY = (int)Main.rockLayer + 140;
            if (centerX < 36 || centerX + 35 >= Main.maxTilesX - 10 || centerY < 20 || centerY + 20 >= Main.maxTilesY - 10)
                return;

            for (int x = centerX - 35; x <= centerX + 35; x++)
            {
                for (int y = centerY - 20; y <= centerY + 20; y++)
                {
                    bool isWallEdge = x <= centerX - 31 || x >= centerX + 31 || y <= centerY - 16 || y >= centerY + 16;
                    if (isWallEdge)
#pragma warning disable IDE0058 // Expression value is never used
                        WorldGen.PlaceTile(x, y, brickType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used
                    else
                        WorldGen.KillTile(x, y, noItem: true);
                }
            }
        }
    }
}
