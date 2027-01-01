using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Biomes
{
    public class DreadnoughtLabWorldGenSystem : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;

            const float passWeight = 8f;
            tasks.Insert(index, new DreadnoughtLabPass("Buried Dreadnought Lab", passWeight));
            totalWeight += passWeight;
        }
    }

    internal sealed class DreadnoughtLabPass : GenPass
    {
        private const int HalfWidth = 26;
        private const int HalfHeight = 12;
        private const int DesertTileRequirement = 390;

        public DreadnoughtLabPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Burying an abandoned Dreadnought research lab beneath the desert";
            if (Main.maxTilesX < 1200 || Main.maxTilesY < 700)
                return;

            int minX = 80 + HalfWidth;
            int maxX = Main.maxTilesX - minX;
            int minY = (int)Main.worldSurface + 65;
            int maxY = (int)Main.rockLayer + 180;
            maxY = System.Math.Min(maxY, Main.maxTilesY - HalfHeight - 80);
            if (minX >= maxX || minY + HalfHeight >= maxY - HalfHeight)
                return;

            int centerX = -1;
            int centerY = -1;
            for (int attempt = 0; attempt < 260; attempt++)
            {
                int x = WorldGen.genRand.Next(minX, maxX);
                int y = WorldGen.genRand.Next(minY + HalfHeight, maxY - HalfHeight);
                if (!IsSuitableSite(x, y))
                    continue;

                centerX = x;
                centerY = y;
                break;
            }

            if (centerX < 0)
                return;

            BuildLab(centerX, centerY);
        }

        private static bool IsSuitableSite(int centerX, int centerY)
        {
            int desertTileCount = 0;
            for (int x = centerX - HalfWidth; x <= centerX + HalfWidth; x++)
            {
                for (int y = centerY - HalfHeight; y <= centerY + HalfHeight; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.LiquidAmount > 0)
                        return false;

                    if (tile.HasTile && Main.tileFrameImportant[tile.TileType])
                        return false;

                    if (tile.HasTile && IsDesertMaterial(tile.TileType))
                        desertTileCount++;
                }
            }

            return desertTileCount >= DesertTileRequirement;
        }

        private static bool IsDesertMaterial(ushort tileType) =>
            tileType == TileID.Sand ||
            tileType == TileID.HardenedSand ||
            tileType == TileID.Sandstone;

        private static void BuildLab(int centerX, int centerY)
        {
            int blockType = ModContent.TileType<DreadnoughtLabBlock>();
            int wallType = ModContent.WallType<DreadnoughtLabWall>();
            for (int x = centerX - HalfWidth; x <= centerX + HalfWidth; x++)
            {
                for (int y = centerY - HalfHeight; y <= centerY + HalfHeight; y++)
                {
                    Tile tile = Main.tile[x, y];
                    tile.LiquidAmount = 0;
                    tile.WallType = (ushort)wallType;

                    bool shell = x == centerX - HalfWidth || x == centerX + HalfWidth
                        || y == centerY - HalfHeight || y == centerY + HalfHeight;
                    bool entry = y == centerY + HalfHeight && x >= centerX - 2 && x <= centerX + 2;
                    if (shell && !entry)
                    {
                        tile.HasTile = true;
                        tile.TileType = (ushort)blockType;
                    }
                    else
                    {
                        tile.HasTile = false;
                    }
                }
            }

            for (int x = centerX - 18; x <= centerX + 18; x++)
            {
                if (x % 6 == 0)
                {
                    Tile floor = Main.tile[x, centerY + HalfHeight - 1];
                    floor.HasTile = true;
                    floor.TileType = (ushort)blockType;
                }
            }

            for (int x = centerX - 12; x <= centerX + 12; x += 24)
            {
                for (int y = centerY - 5; y <= centerY + 1; y++)
                {
                    Tile column = Main.tile[x, y];
                    column.HasTile = true;
                    column.TileType = (ushort)blockType;
                }
            }

            WorldGen.SquareTileFrame(centerX, centerY - HalfHeight, true);
        }
    }
}
