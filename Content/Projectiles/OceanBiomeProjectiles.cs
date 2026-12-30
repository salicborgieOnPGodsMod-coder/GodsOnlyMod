using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Projectiles
{
    public class OceanShockwaveProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/OceanShockwave";

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.light = 0.4f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity *= 0.995f;
            Lighting.AddLight(Projectile.Center, 0.02f, 0.28f, 0.45f);
        }
    }

    public class AbyssalTornadoProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/AbyssalTornado";

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 64;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 210;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.light = 0.55f;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.velocity.X += (float)System.Math.Sin(Projectile.ai[0] * 0.045f) * 0.08f;
            Projectile.velocity.Y -= 0.035f;
            Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.035f) * 0.12f;
            Lighting.AddLight(Projectile.Center, 0.02f, 0.2f, 0.4f);
        }
    }

    public class VoidMeteorProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/VoidMeteor";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.65f;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.18f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.18f, 0.03f, 0.34f);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 16; i++)
            {
                Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 16f) * Main.rand.NextFloat(2f, 6f);
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.Shadowflame, velocity.X, velocity.Y, 100, new Color(155, 55, 240), 1.4f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
    }
}
