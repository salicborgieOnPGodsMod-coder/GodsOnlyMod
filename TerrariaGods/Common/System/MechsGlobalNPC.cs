using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class MechScalingGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private bool appliedCosmicBuff;
        private int cosmicTier;
        private int laserBarrageTimer;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCID.Retinazer
                || entity.type == NPCID.Spazmatism
                || entity.type == NPCID.SkeletronPrime
                || entity.type == NPCID.PrimeCannon
                || entity.type == NPCID.PrimeSaw
                || entity.type == NPCID.PrimeVice
                || entity.type == NPCID.PrimeLaser
                || entity.type == NPCID.TheDestroyer
                || entity.type == NPCID.TheDestroyerBody
                || entity.type == NPCID.TheDestroyerTail
                || entity.type == NPCID.Probe;
        }

        private static bool IsTwin(int type) => type == NPCID.Retinazer || type == NPCID.Spazmatism;
        private static bool IsPrime(int type) => type == NPCID.SkeletronPrime || type == NPCID.PrimeCannon || type == NPCID.PrimeSaw || type == NPCID.PrimeVice || type == NPCID.PrimeLaser;
        private static bool IsDestroyer(int type) => type == NPCID.TheDestroyer || type == NPCID.TheDestroyerBody || type == NPCID.TheDestroyerTail || type == NPCID.Probe;

        public override void SetDefaults(NPC npc)
        {
            if (!Main.hardMode)
                return;

            bool godsOnlyReworkActive = ModLoader.TryGetMod("GodsOnlyMod", out _);
            if (godsOnlyReworkActive)
            {
                if (IsTwin(npc.type) && NPC.downedQueenSlime)
                    cosmicTier = 1;
                else if (IsPrime(npc.type))
                    cosmicTier = 2;
                else if (IsDestroyer(npc.type))
                    cosmicTier = 3;

                return;
            }

            if (IsTwin(npc.type) && NPC.downedQueenSlime)
            {
                cosmicTier = 1;
                npc.lifeMax = (int)(npc.lifeMax * 1.75f);
                npc.damage = (int)(npc.damage * 1.6f);
                npc.defense = (int)(npc.defense * 1.4f);
            }
            else if (IsPrime(npc.type))
            {
                cosmicTier = 2;
                npc.lifeMax = (int)(npc.lifeMax * 2f);
                npc.damage = (int)(npc.damage * 2f);
                npc.defense = (int)(npc.defense * 2f);
            }
            else if (IsDestroyer(npc.type))
            {
                cosmicTier = 3;
                npc.lifeMax = (int)(npc.lifeMax * 4.5f);
                npc.damage = (int)(npc.damage * 3.2f);
                npc.defense = (int)(npc.defense * 2f);
                npc.takenDamageMultiplier *= 0.8f;
            }
        }
        public override void AI(NPC npc)
        {
            if (!Main.hardMode || cosmicTier == 0)
                return;

            if (!appliedCosmicBuff)
            {
                appliedCosmicBuff = true;
                if (Main.netMode != NetmodeID.MultiplayerClient &&
                    (npc.type == NPCID.Retinazer || npc.type == NPCID.SkeletronPrime || npc.type == NPCID.TheDestroyer))
                {
                    string warning = cosmicTier switch
                    {
                        1 => "Queen Slime's astral residue empowers the Twins!",
                        2 => "Cosmic resonance DOUBLES Skeletron Prime's power!",
                        _ => "COSMIC OVERLOAD! The Destroyer awakens at overwhelming strength!"
                    };
                    Main.NewText(warning, cosmicTier == 3 ? new Color(255, 40, 80) : new Color(220, 120, 255));
                }
            }

            // Speed up AI ticks slightly per tier (extra update frames)
            if (cosmicTier >= 2 && Main.GameUpdateCount % 4 == 0)
            {
                npc.position += npc.velocity * (cosmicTier == 3 ? 0.55f : 0.35f);
            }

            // Tier 3 Destroyer Bullet-Hell Laser Barrages
            if (cosmicTier == 3 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (npc.type == NPCID.TheDestroyer || (npc.type == NPCID.TheDestroyerBody && Main.rand.NextBool(12)))
                {
                    laserBarrageTimer++;
                    if (laserBarrageTimer >= 20)
                    {
                        laserBarrageTimer = 10;
                        Player target = Main.player[npc.target];
                        if (target.active && !target.dead)
                        {
                            Vector2 dir = (target.Center - npc.Center).SafeNormalize(Vector2.UnitY);
                            int projDamage = npc.GetAttackDamage_ForProjectiles(45f, 40f);
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(
                                npc.GetSource_FromAI(),
                                npc.Center,
                                dir * 12f,
                                ProjectileID.DeathLaser,
                                projDamage,
                                1.8f,
                                Main.myPlayer
                            );
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                }
            }
        }
    }
}

