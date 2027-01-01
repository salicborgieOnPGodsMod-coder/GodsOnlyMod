using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class OceanDepthWorldGenSystem : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;

            const float passWeight = 35f;
            tasks.Insert(index, new OceanDepthWorldGenPass("Ocean Depth Regions", passWeight));
            totalWeight += passWeight;
        }
    }

    internal sealed class OceanDepthWorldGenPass : GenPass
    {
        public OceanDepthWorldGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Forming the divided ocean depths";
            if (Main.maxTilesX < 2000 || Main.maxTilesY < 900)
                return;

            int leftOceanX = Math.Max(100, Main.maxTilesX / 22);
            int rightOceanX = Main.maxTilesX - leftOceanX;
            int trenchTop = Math.Max((int)Main.worldSurface + 100, (int)Main.rockLayer + 70);
            int trenchBottom = Main.maxTilesY - 520;
            int voidTop = Math.Max(Main.maxTilesY - 470, (int)Main.rockLayer + 250);
            int voidBottom = Main.maxTilesY - 180;

            if (trenchBottom > trenchTop + 80)
                GenerateRegion(leftOceanX, trenchTop, trenchBottom,
                    ModContent.TileType<MarianaTrenchStoneTile>(), ModContent.WallType<MarianaTrenchWall>(), 18, 68);

            if (voidBottom > voidTop + 40)
            {
                GenerateRegion(rightOceanX, voidTop, voidBottom,
                    ModContent.TileType<VoidDepthStoneTile>(), ModContent.WallType<VoidDepthsWall>(), 16, 64);
                GenerateOre(rightOceanX, voidTop, voidBottom, ModContent.TileType<VoidOreTile>());
            }
        }

        private static void GenerateRegion(int centerX, int top, int bottom, int tileType, int wallType, int veins, int spread)
        {
            for (int vein = 0; vein < veins; vein++)
            {
                float depthFraction = (vein + WorldGen.genRand.NextFloat(0.2f, 0.8f)) / veins;
                int x = Utils.Clamp(centerX + WorldGen.genRand.Next(-spread, spread + 1), 40, Main.maxTilesX - 40);
                int y = Utils.Clamp(top + (int)((bottom - top) * depthFraction), 40, Main.maxTilesY - 40);
                double strength = WorldGen.genRand.Next(10, 17);
                int steps = WorldGen.genRand.Next(8, 15);
                WorldGen.TileRunner(x, y, strength, steps, tileType, true);
                PaintWallPocket(x, y, wallType, WorldGen.genRand.Next(12, 21));
            }
        }

        private static void GenerateOre(int centerX, int top, int bottom, int oreType)
        {
            for (int vein = 0; vein < 7; vein++)
            {
                int x = Utils.Clamp(centerX + WorldGen.genRand.Next(-48, 49), 40, Main.maxTilesX - 40);
                int y = Utils.Clamp(WorldGen.genRand.Next(top + 20, bottom - 20), 40, Main.maxTilesY - 40);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 7), WorldGen.genRand.Next(3, 7), oreType, true);
            }
        }

        private static void PaintWallPocket(int centerX, int centerY, int wallType, int radius)
        {
            int horizontalRadius = radius * 2;
            int verticalRadius = radius;
            int minX = Math.Max(10, centerX - horizontalRadius);
            int maxX = Math.Min(Main.maxTilesX - 10, centerX + horizontalRadius);
            int minY = Math.Max(10, centerY - verticalRadius);
            int maxY = Math.Min(Main.maxTilesY - 10, centerY + verticalRadius);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    double dx = (x - centerX) / (double)horizontalRadius;
                    double dy = (y - centerY) / (double)verticalRadius;
                    if (dx * dx + dy * dy > 1d)
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile.WallType == WallID.None)
                        tile.WallType = (ushort)wallType;
                }
            }
        }
    }
}
