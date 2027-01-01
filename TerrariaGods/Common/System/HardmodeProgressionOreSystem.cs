using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class HardmodeProgressionOreSystem : ModSystem
    {
        private bool unhallowedOreGenerated;
        private bool cobaltPairGenerated;
        private bool mythrilPairGenerated;
        private bool adamantitePairGenerated;
        private bool planteraHallowedGenerated;

        public override void Load()
        {
            On_WorldGen.SmashAltar += PreventVanillaAltarOres;
        }

        public override void Unload()
        {
            On_WorldGen.SmashAltar -= PreventVanillaAltarOres;
        }

        private static void PreventVanillaAltarOres(On_WorldGen.orig_SmashAltar orig, int i, int j)
        {
            int savedAltars = WorldGen.altarCount;
            WorldGen.altarCount = 3;
            orig(i, j);
            WorldGen.altarCount = savedAltars + 1;

            if (savedAltars == 0)
            {
                BroadcastMessage("The altars shatter, yet their ancient ores remain sealed by cosmic bosses...", new Color(180, 140, 255));
            }
        }

        public override void ClearWorld()
        {
            unhallowedOreGenerated = false;
            cobaltPairGenerated = false;
            mythrilPairGenerated = false;
            adamantitePairGenerated = false;
            planteraHallowedGenerated = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (unhallowedOreGenerated) tag["unhallowedOreGenerated"] = true;
            if (cobaltPairGenerated) tag["cobaltPairGenerated"] = true;
            if (mythrilPairGenerated) tag["mythrilPairGenerated"] = true;
            if (adamantitePairGenerated) tag["adamantitePairGenerated"] = true;
            if (planteraHallowedGenerated) tag["planteraHallowedGenerated"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            unhallowedOreGenerated = tag.ContainsKey("unhallowedOreGenerated");
            cobaltPairGenerated = tag.ContainsKey("cobaltPairGenerated");
            mythrilPairGenerated = tag.ContainsKey("mythrilPairGenerated");
            adamantitePairGenerated = tag.ContainsKey("adamantitePairGenerated");
            planteraHallowedGenerated = tag.ContainsKey("planteraHallowedGenerated");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            bool godsOnlyReworkActive = ModLoader.TryGetMod("GodsOnlyMod", out _);

            if (Main.hardMode && !unhallowedOreGenerated)
            {
                GenerateBiomeOre(ModContent.TileType<UnhallowedOreTile>(), 0);
                unhallowedOreGenerated = true;
                BroadcastMessage("Dark cosmic energy corrupts the depths with Unhallowed Ore!", new Color(170, 70, 220));
            }

            if (NPC.downedMechBoss2 && !cobaltPairGenerated)
            {
                if (!godsOnlyReworkActive)
                {
                    GenerateOrePair(TileID.Cobalt, TileID.Palladium);
                    BroadcastMessage("The Twins fall! Your world has been generated with Cobalt and Palladium!", new Color(60, 160, 255));
                }
                cobaltPairGenerated = true;
            }

            if (NPC.downedMechBoss3 && !mythrilPairGenerated)
            {
                if (!godsOnlyReworkActive)
                {
                    GenerateOrePair(TileID.Mythril, TileID.Orichalcum);
                    BroadcastMessage("Skeletron Prime shatters! Your world has been blessed with Mythril and Orichalcum!", new Color(80, 235, 150));
                }
                mythrilPairGenerated = true;
            }

            if (NPC.downedMechBoss1 && !adamantitePairGenerated)
            {
                if (!godsOnlyReworkActive)
                {
                    GenerateOrePair(TileID.Adamantite, TileID.Titanium);
                    BroadcastMessage("The Destroyer collapses! Adamantite and Titanium have been generated!", new Color(240, 75, 95));
                }
                adamantitePairGenerated = true;
            }

            if (NPC.downedPlantBoss && !planteraHallowedGenerated)
            {
                int oreTile = ModContent.TileType<HallowedOreTile>();
                GenerateBiomeOre(oreTile, 1);
                GenerateBiomeOre(oreTile, 2);
                planteraHallowedGenerated = true;
                BroadcastMessage("Plantera's seal breaks! Radiant Hallowed Ore awakens in the Hallow and Jungle!", new Color(255, 225, 90));
            }
        }

        private static void GenerateOrePair(int firstOre, int secondOre)
        {
            GenerateOreVeins(firstOre);
            GenerateOreVeins(secondOre);
        }

        private static void GenerateOreVeins(int tileType)
        {
            int veins = Main.maxTilesX / 45;
            if (veins < 35)
                veins = 35;

            int minY = (int)Main.rockLayer;
            if (minY < 150)
                minY = 150;

            int maxY = Main.maxTilesY - 180;
            if (minY >= maxY)
                return;

            for (int i = 0; i < veins; i++)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, maxY);
                double strength = WorldGen.genRand.Next(5, 9);
                int steps = WorldGen.genRand.Next(4, 8);
                WorldGen.TileRunner(x, y, strength, steps, tileType, true);
                SyncTiles(x, y);
            }
        }

        // biomeMode: 0 = Evil, 1 = Jungle, 2 = Hallow
        private static void GenerateBiomeOre(int tileType, int biomeMode)
        {
            int veins = Main.maxTilesX / 70;
            if (veins < 25)
                veins = 25;

            int minY = (int)Main.rockLayer;
            if (minY < 150)
                minY = 150;

            int maxY = Main.maxTilesY - 180;
            if (minY >= maxY)
                return;

            int generated = 0;
            int attempts = veins * 120;
            while (generated < veins && attempts-- > 0)
            {
                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                int y = WorldGen.genRand.Next(minY, maxY);

                bool valid = biomeMode switch
                {
                    0 => IsEvilGround(x, y),
                    1 => IsJungleGround(x, y),
                    _ => IsHallowGround(x, y)
                };

                if (!valid)
                    continue;

                double strength = WorldGen.genRand.Next(4, 8);
                int steps = WorldGen.genRand.Next(4, 7);
                WorldGen.TileRunner(x, y, strength, steps, tileType, true);
                SyncTiles(x, y);
                generated++;
            }
        }

        private static bool IsJungleGround(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.HasTile && (tile.TileType == TileID.Mud || tile.TileType == TileID.JungleGrass);
        }

        private static bool IsHallowGround(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.HasTile && (tile.TileType == TileID.Pearlstone || tile.TileType == TileID.HallowedGrass
                || tile.TileType == TileID.Pearlsand || tile.TileType == TileID.HallowedIce);
        }

        private static bool IsEvilGround(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.HasTile && (tile.TileType == TileID.Ebonstone || tile.TileType == TileID.CorruptGrass
                || tile.TileType == TileID.Ebonsand || tile.TileType == TileID.Crimstone || tile.TileType == TileID.CrimsonGrass
                || tile.TileType == TileID.Crimsand);
        }

        private static void SyncTiles(int x, int y)
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, x, y, 11);
        }

        private static void BroadcastMessage(string message, Color color)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.NewText(message, color);
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(message), color);
            }
        }
    }
}
