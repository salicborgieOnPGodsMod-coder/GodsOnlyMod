using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace GodsOnlyMod.Content.Generation
{
    public class DualEvilWorldGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name == (WorldGen.crimson ? "Crimson" : "Corruption"));
            if (index < 0)
                index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;

            tasks.Insert(index + (index < tasks.Count ? 1 : 0), new SecondEvilPass("Gods Only Second World Evil", 12f));
            totalWeight += 12f;
        }
    }

    public class SecondEvilPass : GenPass
    {
        public SecondEvilPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Seeding the world's other evil";
            if (Main.maxTilesX < 500 || Main.maxTilesY < 500)
                return;

            int oppositeEvilTile = WorldGen.crimson ? TileID.Ebonstone : TileID.Crimstone;
            int centerX = WorldGen.crimson ? Main.maxTilesX / 3 : Main.maxTilesX * 2 / 3;
            int minY = (int)Main.rockLayer + 50;
            int maxY = Main.maxTilesY - 180;
            if (minY >= maxY)
                return;

            for (int i = 0; i < 80; i++)
            {
                int x = WorldGen.genRand.Next(centerX - 160, centerX + 161);
                int y = WorldGen.genRand.Next(minY, maxY);
                x = Utils.Clamp(x, 100, Main.maxTilesX - 101);
                y = Utils.Clamp(y, minY, maxY - 1);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(24, 42), WorldGen.genRand.Next(10, 20), oppositeEvilTile);
            }
        }
    }
}
