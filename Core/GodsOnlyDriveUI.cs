using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class GodsOnlyDriveUI : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
            if (index < 0)
                index = layers.Count;

            layers.Insert(index, new LegacyGameInterfaceLayer("GodsOnlyMod: Void Surge", DrawMeter, InterfaceScaleType.UI));
        }

        private static bool DrawMeter()
        {
            if (Main.gameMenu || Main.LocalPlayer == null || !Main.LocalPlayer.active)
                return true;

            GodsOnlyDrivePlayer drive = Main.LocalPlayer.GetModPlayer<GodsOnlyDrivePlayer>();
            const int width = 210;
            const int height = 16;
            int x = Main.screenWidth / 2 - width / 2;
            int y = Main.screenHeight - 72;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Main.spriteBatch.Draw(pixel, new Rectangle(x - 2, y - 2, width + 4, height + 4), Color.White);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), Color.Black * 0.9f);

            int fillWidth = width * drive.Charge / GodsOnlyDrivePlayer.MaximumCharge;
            if (fillWidth > 0)
            {
                Color chargeColor = drive.OverdriveTicks > 0 ? new Color(235, 235, 255) : new Color(152, 160, 185);
                Main.spriteBatch.Draw(pixel, new Rectangle(x, y, fillWidth, height), chargeColor);
            }

            string label = drive.OverdriveTicks > 0
                ? $"VOID SURGE  {drive.OverdriveTicks / 60 + 1}s"
                : $"VOID SURGE  {drive.Charge}%  [F]";
            Utils.DrawBorderString(Main.spriteBatch, label, new Vector2(x, y - 24), Color.White, 0.8f);
            DrawRedlineTitanBar();
            return true;
        }

        private static void DrawRedlineTitanBar()
        {
            int bossIndex = -1;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<RedlineTitan>())
                {
                    bossIndex = i;
                    break;
                }
            }

            if (bossIndex < 0)
                return;

            NPC boss = Main.npc[bossIndex];
            const int width = 520;
            const int height = 20;
            int x = Main.screenWidth / 2 - width / 2;
            int y = 86;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Main.spriteBatch.Draw(pixel, new Rectangle(x - 3, y - 3, width + 6, height + 6), Color.White);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), new Color(20, 16, 20));
            float lifeRatio = MathHelper.Clamp(boss.life / (float)boss.lifeMax, 0f, 1f);
            Color fillColor = boss.ai[2] > 0f ? new Color(245, 42, 48) : new Color(175, 35, 44);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, (int)(width * lifeRatio), height), fillColor);
            Utils.DrawBorderString(Main.spriteBatch, boss.FullName, new Vector2(Main.screenWidth / 2f, y - 28), Color.White, 0.95f, 0.5f);

            if (boss.ai[3] <= 180f)
            {
                string entrance = Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.Entrance");
                Utils.DrawBorderString(Main.spriteBatch, entrance, new Vector2(Main.screenWidth / 2f, y + height + 10), new Color(235, 70, 75), 0.8f, 0.5f);
            }
        }
    }
}
