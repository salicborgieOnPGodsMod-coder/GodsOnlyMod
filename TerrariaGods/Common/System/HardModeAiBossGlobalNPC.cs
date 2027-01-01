using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class HardmodeBossAIGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int customAttackTimer;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCID.Plantera
                || entity.type == NPCID.GolemHead
                || entity.type == NPCID.GolemHeadFree
                || entity.type == NPCID.CultistBoss
                || entity.type == NPCID.MoonLordCore;
        }

        public override void AI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Player target = Main.player[npc.target];
            if (!target.active || target.dead)
                return;

            customAttackTimer++;

            switch (npc.type)
            {
                // PLANTERA: Launches a fast 8-way burst of high-velocity Thorn Balls / Seeds
                case NPCID.Plantera:
                    if (customAttackTimer >= 100)
                    {
                        customAttackTimer = 5;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);
                        int count = npc.life < npc.lifeMax / 2 ? 7 : 6;
                        for (int i = 0; i < count; i++)
                        {
                            float spread = MathHelper.Lerp(-0.40f, 0.40f, i / (float)(count - 1));
                            Vector2 vel = dir.RotatedBy(spread) * 11f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel, ProjectileID.PoisonSeedPlantera, 42, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // GOLEM: Fires radial bursts of bouncing Fireballs + Eye Beams
                case NPCID.GolemHead:
                case NPCID.GolemHeadFree:
                    if (customAttackTimer >= 150)
                    {
                        customAttackTimer = 25;
                        int fireballCount = 15;
                        for (int i = 0; i < fireballCount; i++)
                        {
                            float angle = MathHelper.TwoPi * i / fireballCount;
                            Vector2 vel = angle.ToRotationVector2() * 9.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel, ProjectileID.Fireball, 48, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // LUNATIC CULTIST: Summons rings of Nebula/Ancient Doom orbs around itself
                case NPCID.CultistBoss:
                    if (customAttackTimer >= 120)
                    {
                        customAttackTimer = 0;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);
                        for (int i = -2; i <= 2; i++)
                        {
                            Vector2 vel = dir.RotatedBy(i * 0.18f) * 12.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel, ProjectileID.CultistBossFireBall, 55, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // MOON LORD: Unleashes a dense 12-way Phantasmal Bolt nova every 2.5 seconds
                case NPCID.MoonLordCore:
                    if (customAttackTimer >= 150)
                    {
                        customAttackTimer = 0;
                        int boltCount = 12;
                        float offset = Main.rand.NextFloat(MathHelper.TwoPi);
                        for (int i = 0; i < boltCount; i++)
                        {
                            float angle = offset + (MathHelper.TwoPi * i / boltCount);
                            Vector2 vel = angle.ToRotationVector2() * 11f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel, ProjectileID.PhantasmalBolt, 65, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;
            }
        }
    }
}
