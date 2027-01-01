using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.MegaExpansion
{
    public class HellfireTempleWorldGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;

            tasks.Insert(index, new HellfireTemplePass("Hellfire Temple", 35f));
            totalWeight += 35f;
        }
    }

    public class HellfireTemplePass : GenPass
    {
        public HellfireTemplePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Raising the Hellfire Temple";
            if (Main.maxTilesX < 400 || Main.maxTilesY < 300)
                return;

            int centerX = Main.maxTilesX / 3;
            int centerY = Main.maxTilesY - 135;
            const int halfWidth = 18;
            const int halfHeight = 7;
            if (centerX - halfWidth < 10 || centerX + halfWidth >= Main.maxTilesX - 10 || centerY - halfHeight < 10 || centerY + halfHeight >= Main.maxTilesY - 10)
                return;

            int brickType = ModContent.TileType<HellfireTempleBrickTile>();
            int platformType = ModContent.TileType<HellfireTemplePlatformTile>();
            int crystalType = ModContent.TileType<HellfireTempleCrystalTile>();
            int pillarType = ModContent.TileType<HellfireTemplePillarTile>();

            for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
            {
                for (int y = centerY - halfHeight; y <= centerY + halfHeight; y++)
                {
                    bool edge = x == centerX - halfWidth || x == centerX + halfWidth || y == centerY - halfHeight || y == centerY + halfHeight;
                    bool doorway = y == centerY + halfHeight && x >= centerX - 1 && x <= centerX + 1;
                    Tile tile = Main.tile[x, y];

                    if (edge && !doorway)
                    {
#pragma warning disable IDE0058 // Expression value is never used
                        WorldGen.PlaceTile(x, y, brickType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used
                    }
                    else
                    {
                        tile.HasTile = false;
                        tile.LiquidAmount = 0;
                        tile.WallType = WallID.HellstoneBrick;
                    }
                }
            }

            for (int x = centerX - halfWidth + 2; x <= centerX + halfWidth - 2; x++)
#pragma warning disable IDE0058 // Expression value is never used
                WorldGen.PlaceTile(x, centerY + halfHeight - 1, platformType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used

            for (int offset = -12; offset <= 12; offset += 24)
            {
#pragma warning disable IDE0058 // Expression value is never used
                WorldGen.PlaceTile(centerX + offset, centerY + 2, pillarType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                WorldGen.PlaceTile(centerX + offset, centerY + 1, crystalType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used
            }

#pragma warning disable IDE0058 // Expression value is never used
            WorldGen.PlaceTile(centerX, centerY - 4, crystalType, mute: true, forced: true);
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
