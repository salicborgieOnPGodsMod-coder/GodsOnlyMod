using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Core
{
    public class HardmodeOreProgression : ModSystem
    {
        private bool firstTierGenerated;
        private bool secondTierGenerated;
        private bool thirdTierGenerated;
        private bool unhallowedGenerated;
        private bool hallowedGenerated;

        public override void ClearWorld()
        {
            firstTierGenerated = false;
            secondTierGenerated = false;
            thirdTierGenerated = false;
            unhallowedGenerated = false;
            hallowedGenerated = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["FirstMechOres"] = firstTierGenerated;
            tag["SecondMechOres"] = secondTierGenerated;
            tag["ThirdMechOres"] = thirdTierGenerated;
            tag["UnhallowedOre"] = unhallowedGenerated;
            tag["HallowedOre"] = hallowedGenerated;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            firstTierGenerated = tag.ContainsKey("FirstMechOres") && tag.GetBool("FirstMechOres");
            secondTierGenerated = tag.ContainsKey("SecondMechOres") && tag.GetBool("SecondMechOres");
            thirdTierGenerated = tag.ContainsKey("ThirdMechOres") && tag.GetBool("ThirdMechOres");
            unhallowedGenerated = tag.ContainsKey("UnhallowedOre") && tag.GetBool("UnhallowedOre");
            hallowedGenerated = tag.ContainsKey("HallowedOre") && tag.GetBool("HallowedOre");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (Main.hardMode && !unhallowedGenerated)
            {
                GenerateBiomeOre(ModContent.TileType<UnhallowedOreTile>(), IsEvilGround, Main.maxTilesX / 50, (int)Main.rockLayer, Main.maxTilesY - 180);
                unhallowedGenerated = true;
                SyncWorldData();
            }

            if (NPC.downedMechBoss2 && !firstTierGenerated)
            {
                GenerateOrePair(TileID.Cobalt, TileID.Palladium);
                firstTierGenerated = true;
                SyncWorldData();
            }

            if (NPC.downedMechBoss3 && !secondTierGenerated)
            {
                GenerateOrePair(TileID.Mythril, TileID.Orichalcum);
                secondTierGenerated = true;
                SyncWorldData();
            }

            if (NPC.downedMechBoss1 && !thirdTierGenerated)
            {
                GenerateOrePair(TileID.Adamantite, TileID.Titanium);
                thirdTierGenerated = true;
                SyncWorldData();
            }

            if (NPC.downedPlantBoss && !hallowedGenerated)
            {
                int oreType = ModContent.TileType<HallowedOreTile>();
                GenerateBiomeOre(oreType, IsJungleGround, Main.maxTilesX / 90, (int)Main.rockLayer, Main.maxTilesY - 180);
                GenerateBiomeOre(oreType, IsHallowGround, Main.maxTilesX / 90, (int)Main.rockLayer, Main.maxTilesY - 180);
                hallowedGenerated = true;
                SyncWorldData();
            }
        }

        private static void GenerateOrePair(int firstOre, int secondOre)
        {
            GenerateVeins(firstOre, Main.maxTilesX / 45, (int)Main.rockLayer, Main.maxTilesY - 180);
            GenerateVeins(secondOre, Main.maxTilesX / 45, (int)Main.rockLayer, Main.maxTilesY - 180);
        }

        private static void GenerateVeins(int tileType, int amount, int minY, int maxY)
        {
            amount = amount < 24 ? 24 : amount;
            if (Main.maxTilesX <= 250 || minY >= maxY)
                return;

            for (int i = 0; i < amount; i++)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, maxY);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(4, 8), tileType, true);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, 16);
            }
        }

        private static void GenerateBiomeOre(int tileType, System.Func<int, int, bool> groundCheck, int amount, int minY, int maxY)
        {
            if (Main.maxTilesX <= 250 || minY >= maxY)
                return;

            amount = amount < 20 ? 20 : amount;
            int attempts = amount * 100;
            while (amount > 0 && attempts-- > 0)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, maxY);
                if (!groundCheck(x, y))
                    continue;

                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 8), WorldGen.genRand.Next(3, 7), tileType, true);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, 16);
                amount--;
            }
        }

        private static bool IsEvilGround(int x, int y)
        {
            ushort tileType = Main.tile[x, y].TileType;
            return Main.tile[x, y].HasTile && (tileType == TileID.Ebonstone || tileType == TileID.Crimstone || tileType == TileID.Ebonsand || tileType == TileID.Crimsand);
        }

        private static bool IsJungleGround(int x, int y)
        {
            ushort tileType = Main.tile[x, y].TileType;
            return Main.tile[x, y].HasTile && (tileType == TileID.JungleGrass || tileType == TileID.Mud);
        }

        private static bool IsHallowGround(int x, int y)
        {
            ushort tileType = Main.tile[x, y].TileType;
            return Main.tile[x, y].HasTile && (tileType == TileID.Pearlstone || tileType == TileID.Pearlsand || tileType == TileID.HallowedGrass);
        }

        private static void SyncWorldData()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
