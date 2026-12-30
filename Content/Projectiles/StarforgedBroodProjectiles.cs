using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Content.Projectiles
{
    public class StarforgedBroodMinion : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.timeLeft = 18000;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                owner.ClearBuff(ModContent.BuffType<StarforgedBroodcallerBuff>());
                return;
            }

            if (owner.HasBuff(ModContent.BuffType<StarforgedBroodcallerBuff>()))
                Projectile.timeLeft = 2;

            NPC target = FindTarget(owner);
            Vector2 destination = target != null
                ? target.Center + new Vector2(-85f * owner.direction, -95f)
                : owner.Center + new Vector2(-65f * owner.direction, -80f + (float)System.Math.Sin(Main.GameUpdateCount * 0.04f) * 18f);
            Vector2 offset = destination - Projectile.Center;
            Vector2 desiredVelocity = offset.SafeNormalize(Vector2.Zero) * System.Math.Min(19f, offset.Length() * 0.09f);
            Projectile.velocity = (Projectile.velocity * 22f + desiredVelocity) / 23f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (target == null)
            {
                Projectile.localAI[0] = 0f;
                return;
            }

            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 54f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.localAI[0] = 0f;
                Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 16f;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, velocity, ModContent.ProjectileType<StarforgedScaleSpear>(), Projectile.damage, 4f, Projectile.owner);
            }
        }

        private NPC FindTarget(Player owner)
        {
            int assignedTarget = owner.MinionAttackTargetNPC;
            if (assignedTarget >= 0 && assignedTarget < Main.maxNPCs && Main.npc[assignedTarget].CanBeChasedBy(this))
                return Main.npc[assignedTarget];

            NPC closest = null;
            float closestDistance = 820f * 820f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC candidate = Main.npc[i];
                if (!candidate.CanBeChasedBy(this))
                    continue;

                float distance = Vector2.DistanceSquared(candidate.Center, Projectile.Center);
                if (distance < closestDistance)
                {
                    closest = candidate;
                    closestDistance = distance;
                }
            }

            return closest;
        }
    }

    public class StarforgedScaleSpear : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.45f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.28f, 0.06f, 0.2f);
        }
    }
}
