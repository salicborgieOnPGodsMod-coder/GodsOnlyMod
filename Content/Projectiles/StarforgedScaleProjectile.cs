using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Projectiles
{
    public class StarforgedScaleProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 260;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.4f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.22f, 0.16f, 0.42f);
        }
    }

    public class VoidWormOrbProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/VoidWormOrb";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.7f;
        }

        public override void AI()
        {
            Projectile.rotation += 0.08f;
            Lighting.AddLight(Projectile.Center, 0.38f, 0.08f, 0.72f);
        }

    }

    public class VoidWormLaserProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/VoidWormLaser";

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.8f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.5f, 0.12f, 0.9f);
        }
    }
}
