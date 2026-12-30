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
            DrawMeridianEventBar();
            DrawStarforgedWormBar();
            DrawVoidforgedTriarchyBars();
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

        private static void DrawMeridianEventBar()
        {
            if (!MeridianPrismEventSystem.Active)
                return;

            const int width = 430;
            const int height = 14;
            int x = Main.screenWidth / 2 - width / 2;
            int y = 124;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Main.spriteBatch.Draw(pixel, new Rectangle(x - 2, y - 2, width + 4, height + 4), Color.White);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), new Color(22, 18, 30));
            float progress = MathHelper.Clamp(MeridianPrismEventSystem.GuardianKills / (float)MeridianPrismEventSystem.ShieldKillRequirement, 0f, 1f);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, (int)(width * progress), height), new Color(153, 91, 220));
            string label = MeridianPrismEventSystem.GuardianKills >= MeridianPrismEventSystem.ShieldKillRequirement
                ? Language.GetTextValue("Mods.GodsOnlyMod.Events.MeridianPrism.ShieldOpen")
                : Language.GetTextValue("Mods.GodsOnlyMod.Events.MeridianPrism.Shielded", MeridianPrismEventSystem.GuardianKills, MeridianPrismEventSystem.ShieldKillRequirement);
            Utils.DrawBorderString(Main.spriteBatch, label, new Vector2(Main.screenWidth / 2f, y - 23), Color.White, 0.8f, 0.5f);
        }

        private static void DrawStarforgedWormBar()
        {
            int wormIndex = -1;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<VoidWormHead>())
                {
                    wormIndex = i;
                    break;
                }
            }

            if (wormIndex < 0)
                return;

            NPC worm = Main.npc[wormIndex];
            const int width = 540;
            const int height = 20;
            int x = Main.screenWidth / 2 - width / 2;
            int y = 86;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Main.spriteBatch.Draw(pixel, new Rectangle(x - 3, y - 3, width + 6, height + 6), Color.White);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), new Color(20, 17, 29));
            float ratio = MathHelper.Clamp(worm.life / (float)worm.lifeMax, 0f, 1f);
            Main.spriteBatch.Draw(pixel, new Rectangle(x, y, (int)(width * ratio), height), new Color(146, 86, 211));
            Texture2D icon = ModContent.Request<Texture2D>("GodsOnlyMod/Content/NPCs/VoidWormIcon").Value;
            Main.spriteBatch.Draw(icon, new Rectangle(x - 48, y - 14, 48, 48), Color.White);
            Utils.DrawBorderString(Main.spriteBatch, worm.FullName, new Vector2(Main.screenWidth / 2f, y - 28), Color.White, 0.95f, 0.5f);
        }

        private static void DrawVoidforgedTriarchyBars()
        {
            int[] bossTypes =
            {
                ModContent.NPCType<VoidforgedAxiom>(),
                ModContent.NPCType<VoidforgedVantor>(),
                ModContent.NPCType<VoidforgedSeraphel>()
            };
            Color[] colors =
            {
                new Color(166, 68, 231),
                new Color(202, 134, 48),
                new Color(58, 197, 225)
            };

            int barIndex = 0;
            for (int typeIndex = 0; typeIndex < bossTypes.Length; typeIndex++)
            {
                NPC boss = null;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (Main.npc[i].active && Main.npc[i].type == bossTypes[typeIndex])
                    {
                        boss = Main.npc[i];
                        break;
                    }
                }

                if (boss == null)
                    continue;

                const int width = 460;
                const int height = 13;
                int x = Main.screenWidth / 2 - width / 2;
                int y = 154 + barIndex * 42;
                Texture2D pixel = TextureAssets.MagicPixel.Value;
                Main.spriteBatch.Draw(pixel, new Rectangle(x - 2, y - 2, width + 4, height + 4), Color.White);
                Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), new Color(18, 17, 26));
                float ratio = MathHelper.Clamp(boss.life / (float)boss.lifeMax, 0f, 1f);
                Main.spriteBatch.Draw(pixel, new Rectangle(x, y, (int)(width * ratio), height), colors[typeIndex]);
                Utils.DrawBorderString(Main.spriteBatch, boss.FullName, new Vector2(Main.screenWidth / 2f, y - 22), Color.White, 0.75f, 0.5f);
                barIndex++;
            }
        }
    }
}
