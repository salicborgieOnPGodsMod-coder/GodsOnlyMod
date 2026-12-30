using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Projectiles
{
    public class GloamWispMinion : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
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
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            NPC target = FindTarget(owner);
            Vector2 destination = target != null
                ? target.Center + new Vector2(-70f * owner.direction, -70f)
                : owner.Center + new Vector2(-55f * owner.direction, -65f + (float)System.Math.Sin(Main.GameUpdateCount * 0.045f) * 18f);
            Vector2 offset = destination - Projectile.Center;
            Vector2 desiredVelocity = offset.SafeNormalize(Vector2.Zero) * System.Math.Min(18f, offset.Length() * 0.08f);
            Projectile.velocity = (Projectile.velocity * 24f + desiredVelocity) / 25f;
            Projectile.rotation = Projectile.velocity.X * 0.035f;

            if (target == null)
            {
                Projectile.localAI[0] = 0f;
                return;
            }

            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 72f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.localAI[0] = 0f;
                Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 13f;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, velocity, ModContent.ProjectileType<GloamWispBolt>(), Projectile.damage, 2f, Projectile.owner);
            }
        }

        private NPC FindTarget(Player owner)
        {
            int assignedTarget = owner.MinionAttackTargetNPC;
            if (assignedTarget >= 0 && assignedTarget < Main.maxNPCs && Main.npc[assignedTarget].CanBeChasedBy(this))
                return Main.npc[assignedTarget];

            NPC closest = null;
            float closestDistance = 760f * 760f;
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

    public class GloamWispBolt : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.6f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.45f, 0.08f, 0.12f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 120);
        }
    }
}
