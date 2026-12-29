using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Projectiles
{
    public class NullShardProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/Content/Projectiles/NullShardProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            float spinDirection = Projectile.ai[0] < 0f ? -1f : 1f;
            Projectile.velocity = Projectile.velocity.RotatedBy(spinDirection * 0.012f);
            Projectile.rotation += spinDirection * 0.16f;
            if (Main.rand.NextBool(3))
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WhiteTorch);
                Main.dust[dustIndex].velocity *= 0.2f;
                Main.dust[dustIndex].noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = texture.Size() * 0.5f;
            Main.spriteBatch.Draw(texture, position, null, Color.White * 0.32f, Projectile.rotation, origin, 1.7f, SpriteEffects.None, 0f);
            Main.EntitySpriteDraw(texture, position, null, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None);
            return false;
        }
    }
}
