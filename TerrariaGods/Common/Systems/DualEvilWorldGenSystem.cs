using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class DualEvilWorldGenSystem : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            if (ModLoader.TryGetMod("GodsOnlyMod", out _))
                return;

            int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count - 1;

            tasks.Insert(index + 1, new OppositeEvilBiomePass("Second World Evil", 20f));
            totalWeight += 20f;
        }
    }

    public class OppositeEvilBiomePass : GenPass
    {
        public OppositeEvilBiomePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Seeding the world's second evil...";
            if (Main.maxTilesX < 400 || Main.maxTilesY < 500)
                return;

            int evilTile = WorldGen.crimson ? TileID.Ebonstone : TileID.Crimstone;
            int centerX = WorldGen.crimson ? Main.maxTilesX * 2 / 3 : Main.maxTilesX / 3;
            int centerY = (int)Main.rockLayer + 120;
            int minX = 100;
            int maxX = Main.maxTilesX - 100;
            int minY = (int)Main.rockLayer + 40;
            int maxY = Main.maxTilesY - 150;
            if (minX >= maxX || minY >= maxY)
                return;

            for (int i = 0; i < 28; i++)
            {
                int x = WorldGen.genRand.Next(centerX - 180, centerX + 181);
                int y = WorldGen.genRand.Next(centerY - 90, centerY + 91);
                x = x < minX ? minX : x >= maxX ? maxX - 1 : x;
                y = y < minY ? minY : y >= maxY ? maxY - 1 : y;
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(20, 36), WorldGen.genRand.Next(8, 16), evilTile);
            }
        }
    }
}
