using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Projectiles
{
    public class VoidforgedShard : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.65f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            float pulse = 0.72f + (float)System.Math.Sin(Main.GameUpdateCount * 0.16f) * 0.18f;
            Lighting.AddLight(Projectile.Center, 0.48f * pulse, 0.12f * pulse, 0.72f * pulse);
        }
    }
}
