using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Core
{
    public class VoidBiomePlayer : ModPlayer
    {
        public bool OceanBelowActive { get; private set; }
        public bool MarianaTrenchActive { get; private set; }
        public bool UndergroundVoidActive { get; private set; }
        public bool HasVoidDivingSuit { get; set; }

        public override void ResetEffects()
        {
            HasVoidDivingSuit = false;
        }

        public override void PostUpdate()
        {
            if (Main.GameUpdateCount % 15 == (ulong)(Player.whoAmI % 15))
            {
                int centerX = (int)(Player.Center.X / 16f);
                int centerY = (int)(Player.Center.Y / 16f);
                OceanBelowActive = Player.wet && CountBiomeTiles(centerX, centerY,
                    ModContent.TileType<OceanStoneTile>(), ModContent.TileType<GlowingCoralTile>());
                MarianaTrenchActive = Player.wet && Player.ZoneRockLayerHeight && CountBiomeTiles(centerX, centerY,
                    ModContent.TileType<MarianaStoneTile>(), ModContent.TileType<AncientRuinTile>());
                UndergroundVoidActive = NPC.downedMoonlord && Player.wet && Player.ZoneRockLayerHeight && CountBiomeTiles(centerX, centerY,
                    ModContent.TileType<VoidstoneTile>(), ModContent.TileType<VoidCrystalTile>());
            }

            if (UndergroundVoidActive && !HasVoidDivingSuit)
            {
                Player.AddBuff(ModContent.BuffType<VoidPressureDebuff>(), 2);
                if (Main.netMode != NetmodeID.MultiplayerClient && Main.GameUpdateCount % 900 == 0
                    && !NPC.AnyNPCs(ModContent.NPCType<LivingDarkness>()))
                {
                    NPC.NewNPC(Player.GetSource_FromThis(), (int)Player.Center.X - 260, (int)Player.Center.Y - 100, ModContent.NPCType<LivingDarkness>());
                }
            }

            if ((OceanBelowActive || MarianaTrenchActive || UndergroundVoidActive)
                && Main.netMode != NetmodeID.Server && Main.rand.NextBool(8))
            {
                Vector2 spawn = Player.Center + new Vector2(Main.rand.NextFloat(-520f, 520f), Main.rand.NextFloat(-320f, 320f));
                int dustIndex = Dust.NewDust(spawn, 1, 1, UndergroundVoidActive ? DustID.Shadowflame : DustID.BlueTorch, 0f, -0.5f, 130, default, 1.2f);
                Main.dust[dustIndex].noGravity = true;
            }
        }

        private static bool CountBiomeTiles(int centerX, int centerY, int firstType, int secondType)
        {
            int count = 0;
            int left = System.Math.Max(1, centerX - 45);
            int right = System.Math.Min(Main.maxTilesX - 1, centerX + 45);
            int top = System.Math.Max(1, centerY - 32);
            int bottom = System.Math.Min(Main.maxTilesY - 1, centerY + 32);

            for (int x = left; x <= right; x++)
            {
                for (int y = top; y <= bottom; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && (tile.TileType == firstType || tile.TileType == secondType) && ++count >= 120)
                        return true;
                }
            }

            return false;
        }
    }

    public class VoidPressureDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.GetModPlayer<VoidBiomePlayer>().HasVoidDivingSuit)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
                return;
            }

            player.lifeRegen -= 30;
            player.statDefense -= 20;
        }
    }
}
