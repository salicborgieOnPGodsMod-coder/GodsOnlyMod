using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public static class AstralOreUnlockSystem
    {
        public static void UnlockAstralOre()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || DownedBossSystem.downedAstralDeus)
                return;

            DownedBossSystem.downedAstralDeus = true;
            Color messageColor = new Color(190, 135, 255);
            const string message = "Astral Deus has fallen! Astral Ore has awakened in the caverns and can now be mined.";
            int tileType = ModContent.TileType<AstralOreTile>();
            int veinCount = (int)(Main.maxTilesX * Main.maxTilesY * 0.000015);
            int minY = (int)Main.rockLayer;
            int maxY = Main.maxTilesY - 150;

            for (int i = 0; i < veinCount; i++)
            {
                int x = WorldGen.genRand.Next(60, Main.maxTilesX - 60);
                int y = WorldGen.genRand.Next(minY, maxY);
                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 7), WorldGen.genRand.Next(3, 6), tileType);

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, 7);
            }

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(message), messageColor);
            }
            else
            {
                Main.NewText(message, messageColor);
            }
        }
    }
}
