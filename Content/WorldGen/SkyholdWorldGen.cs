using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Content.Generation
{
    public class SkyholdWorldGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int islandPass = tasks.FindIndex(pass => pass.Name == "Floating Islands");
            int index = islandPass >= 0 ? islandPass + 1 : tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;

            tasks.Insert(index, new SkyholdGenPass("Gods Only Skyholds", 20f));
            totalWeight += 20f;
        }
    }

    public class SkyholdGenPass : GenPass
    {
        public SkyholdGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Forming the distant skyholds";
            if (Main.maxTilesX < 500 || Main.maxTilesY < 350)
                return;

            for (int island = 0; island < 3; island++)
            {
                int radiusX = 25 + island * 3;
                int radiusY = 12 + island * 2;
                if (!TryFindClearSite(radiusX, radiusY, out Point center))
                    continue;

                BuildPlanetoid(center.X, center.Y, radiusX, radiusY);
                BuildLaboratory(center.X, center.Y - radiusY + 1, island);
                WorldGen.PlaceTile(center.X, center.Y, ModContent.TileType<SkyholdBeaconTile>(), mute: true, forced: true);
            }
        }

        private static bool TryFindClearSite(int radiusX, int radiusY, out Point center)
        {
            int minY = 45;
            int maxY = (int)Main.worldSurface - 75;
            if (maxY <= minY)
            {
                center = Point.Zero;
                return false;
            }

            for (int attempt = 0; attempt < 120; attempt++)
            {
                int x = WorldGen.genRand.Next(45, Main.maxTilesX - 45);
                int y = WorldGen.genRand.Next(minY, maxY);
                if (!IsAreaClear(x, y, radiusX, radiusY))
                    continue;

                center = new Point(x, y);
                return true;
            }

            center = Point.Zero;
            return false;
        }

        private static bool IsAreaClear(int centerX, int centerY, int radiusX, int radiusY)
        {
            for (int x = centerX - radiusX - 18; x <= centerX + radiusX + 18; x++)
            {
                for (int y = centerY - radiusY - 16; y <= centerY + radiusY + 3; y++)
                {
                    if (Main.tile[x, y].HasTile)
                        return false;
                }
            }

            return true;
        }

        private static void BuildPlanetoid(int centerX, int centerY, int radiusX, int radiusY)
        {
            int stoneType = ModContent.TileType<SkyholdStoneTile>();
            for (int x = -radiusX; x <= radiusX; x++)
            {
                for (int y = -radiusY; y <= radiusY; y++)
                {
                    float shape = (x * x) / (float)(radiusX * radiusX) + (y * y) / (float)(radiusY * radiusY);
                    float surfaceCut = -radiusY * 0.55f + System.Math.Abs(x) * 0.08f;
                    if (shape <= 1f && (y >= surfaceCut || shape <= 0.78f))
                        WorldGen.PlaceTile(centerX + x, centerY + y, stoneType, mute: true, forced: true);
                }
            }
        }

        private static void BuildLaboratory(int centerX, int floorY, int islandStyle)
        {
            const int halfWidth = 16;
            const int roofOffset = 13;
            for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
            {
                for (int y = floorY - roofOffset; y <= floorY; y++)
                {
                    bool doorway = x >= centerX - 1 && x <= centerX + 1 && y == floorY;
                    bool wall = x == centerX - halfWidth || x == centerX + halfWidth || y == floorY - roofOffset || y == floorY;
                    Tile tile = Main.tile[x, y];
                    tile.LiquidAmount = 0;
                    tile.WallType = WallID.GrayBrick;
                    if (wall && !doorway)
                        WorldGen.PlaceTile(x, y, TileID.GrayBrick, mute: true, forced: true);
                    else
                        tile.HasTile = false;
                }
            }

            WorldGen.PlaceTile(centerX - halfWidth, floorY - 7, TileID.Glass, mute: true, forced: true);
            WorldGen.PlaceTile(centerX + halfWidth, floorY - 7, TileID.Glass, mute: true, forced: true);
            WorldGen.PlaceTile(centerX - 6, floorY - 1, TileID.LunarCraftingStation, mute: true, forced: true);
            WorldGen.PlaceTile(centerX + 11, floorY - 1, TileID.Torches, mute: true, forced: true);
            WorldGen.PlaceTile(centerX - 11, floorY - 1, TileID.Torches, mute: true, forced: true);

            int chestIndex = WorldGen.PlaceChest(centerX + 7, floorY - 1, TileID.Containers);
            if (chestIndex >= 0 && Main.chest[chestIndex] != null)
            {
                Chest chest = Main.chest[chestIndex];
                Item firstItem = chest.item[0];
                Item secondItem = chest.item[1];
                Item thirdItem = chest.item[2];
                firstItem.SetDefaults(islandStyle == 1 ? ItemID.GravitationPotion : ItemID.FeatherfallPotion);
                firstItem.stack = 2;
                secondItem.SetDefaults(ItemID.Cloud);
                secondItem.stack = 25;
                thirdItem.SetDefaults(ItemID.FallenStar);
                thirdItem.stack = 3;
            }
        }
    }
}
