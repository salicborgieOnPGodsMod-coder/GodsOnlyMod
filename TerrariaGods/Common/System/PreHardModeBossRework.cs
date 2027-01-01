using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class PreHardmodeBossRework : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int customAttackTimer;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCID.KingSlime
                || entity.type == NPCID.EyeofCthulhu
                || entity.type == NPCID.EaterofWorldsHead
                || entity.type == NPCID.EaterofWorldsBody
                || entity.type == NPCID.EaterofWorldsTail
                || entity.type == NPCID.BrainofCthulhu
                || entity.type == NPCID.QueenBee
                || entity.type == NPCID.SkeletronHead
                || entity.type == NPCID.SkeletronHand
                || entity.type == NPCID.WallofFlesh
                || entity.type == NPCID.WallofFleshEye;
        }

        public override void SetDefaults(NPC npc)
        {
            switch (npc.type)
            {
                case NPCID.KingSlime:
                    npc.lifeMax = (int)(npc.lifeMax * 1.40f);
                    npc.damage = (int)(npc.damage * 1.25f);
                    npc.defense += 4;
                    break;

                case NPCID.EyeofCthulhu:
                    npc.lifeMax = (int)(npc.lifeMax * 1.50f);
                    npc.damage = (int)(npc.damage * 1.30f);
                    npc.defense += 6;
                    break;

                case NPCID.EaterofWorldsHead:
                case NPCID.EaterofWorldsBody:
                case NPCID.EaterofWorldsTail:
                case NPCID.BrainofCthulhu:
                    npc.lifeMax = (int)(npc.lifeMax * 1.65f);
                    npc.damage = (int)(npc.damage * 1.35f);
                    npc.defense += 8;
                    break;

                case NPCID.QueenBee:
                    npc.lifeMax = (int)(npc.lifeMax * 1.75f);
                    npc.damage = (int)(npc.damage * 1.40f);
                    npc.defense += 10;
                    break;

                case NPCID.SkeletronHead:
                case NPCID.SkeletronHand:
                    npc.lifeMax = (int)(npc.lifeMax * 1.90f);
                    npc.damage = (int)(npc.damage * 1.45f);
                    npc.defense += 12;
                    break;

                case NPCID.WallofFlesh:
                case NPCID.WallofFleshEye:
                    npc.lifeMax = (int)(npc.lifeMax * 2.20f);
                    npc.damage = (int)(npc.damage * 1.60f);
                    npc.defense += 15;
                    break;
            }
        }

        public override void AI(NPC npc)
        {
            // Speed boost for Wall of Flesh below 50% HP
            if (npc.type == NPCID.WallofFlesh && npc.life < npc.lifeMax / 2)
            {
                npc.position += npc.velocity * 0.25f;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Player target = Main.player[npc.target];
            if (!target.active || target.dead)
                return;

            customAttackTimer++;
            IEntitySource source = npc.GetSource_FromAI();

            switch (npc.type)
            {
                // KING SLIME: Spiked slime volley
                case NPCID.KingSlime:
                    if (customAttackTimer >= 180)
                    {
                        customAttackTimer = 0;
                        int count = npc.life < npc.lifeMax / 2 ? 5 : 3;
                        Vector2 baseDir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);

                        for (int i = 0; i < count; i++)
                        {
                            float spread = MathHelper.Lerp(-0.35f, 0.35f, i / (float)(count - 1));
                            Vector2 vel = baseDir.RotatedBy(spread) * 8.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, ProjectileID.SpikedSlimeSpike, 15, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // EYE OF CTHULHU: Demon Scythes in Phase 2 (< 50% HP)
                case NPCID.EyeofCthulhu:
                    if (npc.life < npc.lifeMax / 2 && customAttackTimer >= 145)
                    {
                        customAttackTimer = 0;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);

                        for (int i = -1; i <= 1; i++)
                        {
                            Vector2 vel = dir.RotatedBy(i * 0.22f) * 9f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, ProjectileID.DemonSickle, 18, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // EATER OF WORLDS / BRAIN OF CTHULHU: Cursed Flames / Golden Shower streams
                case NPCID.EaterofWorldsHead:
                case NPCID.BrainofCthulhu:
                    if (customAttackTimer >= 165)
                    {
                        customAttackTimer = 0;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);
                        int projType = npc.type == NPCID.EaterofWorldsHead ? ProjectileID.CursedFlameHostile : ProjectileID.GoldenShowerHostile;

                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 vel = dir.RotatedBy(i * 0.15f) * 8.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, projType, 20, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // QUEEN BEE: 5-stinger fan burst
                case NPCID.QueenBee:
                    if (customAttackTimer >= 135)
                    {
                        customAttackTimer = 0;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);

                        for (int i = -2; i <= 2; i++)
                        {
                            Vector2 vel = dir.RotatedBy(i * 0.16f) * 10f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, ProjectileID.HornetStinger, 22, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // SKELETRON: 6-way ring of skulls below 60% HP
                case NPCID.SkeletronHead:
                    if (npc.life < npc.lifeMax * 0.6f && customAttackTimer >= 160)
                    {
                        customAttackTimer = 0;
                        int skullCount = 6;

                        for (int i = 0; i < skullCount; i++)
                        {
                            float angle = MathHelper.TwoPi * i / skullCount;
                            Vector2 vel = angle.ToRotationVector2() * 7.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, ProjectileID.Skull, 25, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;

                // WALL OF FLESH: Spread Demon Scythes
                case NPCID.WallofFlesh:
                    if (customAttackTimer >= 150)
                    {
                        customAttackTimer = 0;
                        Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);

                        for (int i = -1; i <= 1; i++)
                        {
                            Vector2 vel = dir.RotatedBy(i * 0.18f) * 9.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(source, npc.Center, vel, ProjectileID.DemonSickle, 28, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                    break;
            }
        }
    }
}
