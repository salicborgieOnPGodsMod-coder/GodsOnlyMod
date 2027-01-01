using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalTiles
{
    public class ProgressionLockGlobalTile : GlobalTile
    {
        private static int warningCooldown;

        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            // 1. Lock Shadow Orbs & Crimson Hearts behind Eye of Cthulhu
            if (type == TileID.ShadowOrbs && !NPC.downedBoss1)
            {
                SendTileWarning("A cosmic seal protects this orb! Defeat the Eye of Cthulhu first.");
                return false;
            }

            // 2. Lock Plantera's Bulb behind all 3 Mechanical Bosses
            if (type == TileID.PlanteraBulb && (!NPC.downedMechBoss3 || !NPC.downedMechBoss2 || !NPC.downedMechBoss1))
            {
                SendTileWarning("The jungle's heart refuses to bloom until all three Mechanical Guardians fall!");
                return false;
            }

            return base.CanKillTile(i, j, type, ref blockDamaged);
        }

        public override bool CanExplode(int i, int j, int type)
        {
            // Prevent bombs/dynamite from bypassing the tile locks
            if (type == TileID.ShadowOrbs && !NPC.downedBoss1)
                return false;

            if (type == TileID.PlanteraBulb && (!NPC.downedMechBoss1 || !NPC.downedMechBoss2 || !NPC.downedMechBoss3))
                return false;

            return base.CanExplode(i, j, type);
        }

        private static void SendTileWarning(string message)
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            // Small cooldown so swinging a pickaxe doesn't spam 60 messages per second
            if (Main.GameUpdateCount - warningCooldown > 90)
            {
                warningCooldown = (int)Main.GameUpdateCount;
                Main.NewText(message, new Color(255, 85, 85));
            }
        }
    }
}
