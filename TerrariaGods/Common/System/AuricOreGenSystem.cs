using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class AuricOreSpawnSystem : ModSystem
    {
        public static bool spawnedAuricOre = false;

        public override void ClearWorld()
        {
            spawnedAuricOre = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (spawnedAuricOre)
                tag["spawnedAuricOre"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            spawnedAuricOre = tag.ContainsKey("spawnedAuricOre");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = spawnedAuricOre;
            writer.Write(flags);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            spawnedAuricOre = flags[0];
        }

        // Call this inside YharonBlazingDragon.OnKill()
        public static void SpawnAuricTeslaOre()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || spawnedAuricOre)
                return;

            spawnedAuricOre = true;
            int tileType = ModContent.TileType<AuricTeslaOreTile>();
            int veinCount = (int)(Main.maxTilesX * Main.maxTilesY * 0.00009);
            int minY = (int)Main.rockLayer + 80;
            int maxY = Main.maxTilesY - 120;

            for (int k = 0; k < veinCount; k++)
            {
                int x = WorldGen.genRand.Next(60, Main.maxTilesX - 60);
                int y = WorldGen.genRand.Next(minY, maxY);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(5, 9), WorldGen.genRand.Next(4, 8), tileType);

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, 9);
            }

            const string message = "The caverns ignite with golden lightning — Auric Tesla Ore has blessed the depths!";
            Color textColor = new Color(255, 215, 75);

            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(message, textColor);
            else if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(message), textColor);
            }
        }
    }
}
