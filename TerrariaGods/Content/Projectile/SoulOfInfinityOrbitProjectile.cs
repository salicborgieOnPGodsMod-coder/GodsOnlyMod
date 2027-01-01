using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Players;

namespace GodsOnlyMod.TerrariaGods.Content.Projectiles
{
    public class SoulOfInfinityOrbitProjectile : ModProjectile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Projectile/SoulOfInfinityOrbitProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 14;
            Projectile.alpha = 20;
        }

        public override void AI()
        {
            if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
            {
                Projectile.Kill();
                return;
            }

            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<SoulOfInfinityPlayer>().HasSoulOfInfinity)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            float phase = (float)Main.GameUpdateCount * 0.035f + Projectile.ai[0] * MathHelper.PiOver2;
            float horizontal = (float)System.Math.Sin(phase) * 88f;
            float vertical = (float)System.Math.Sin(phase * 2f) * 46f;
            Projectile.Center = owner.Center + new Vector2(horizontal, vertical);
            Projectile.rotation = phase;

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(1.2f, 1.2f), 100, GetOrbitColor(), 1.2f);
                dust.noGravity = true;
            }
        }

        private Color GetOrbitColor()
        {
            switch ((int)Projectile.ai[0] % 4)
            {
                case 0: return new Color(255, 82, 125);
                case 1: return new Color(255, 213, 87);
                case 2: return new Color(71, 225, 255);
                default: return new Color(178, 106, 255);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, GetOrbitColor(), Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            return false;
        }

        public override bool? CanDamage() => Projectile.owner >= 0
            && Projectile.owner < Main.maxPlayers
            && Main.player[Projectile.owner].GetModPlayer<SoulOfInfinityPlayer>().HasSoulOfInfinity;
    }
}
