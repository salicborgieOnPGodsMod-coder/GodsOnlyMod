using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Projectiles
{
    public class AstralSeekingShardProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Projectile/AstralSeekingShardProjectile";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.65f;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.timeLeft > 150)
            {
                int targetIndex = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
                if (targetIndex >= 0)
                {
                    Player target = Main.player[targetIndex];
                    if (target.active && !target.dead && Vector2.DistanceSquared(Projectile.Center, target.Center) < 520f * 520f)
                    {
                        Vector2 desiredVelocity = Projectile.DirectionTo(target.Center) * 11f;
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.018f);
                    }
                }
            }

            if (Main.rand.NextBool(3))
            {
                Dust mote = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, -Projectile.velocity * 0.12f, 120, new Color(186, 129, 255), 0.8f);
                mote.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(205, 165, 255, 230);
    }
}
