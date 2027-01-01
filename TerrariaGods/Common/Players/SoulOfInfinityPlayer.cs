using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Common.Players
{
    public class SoulOfInfinityPlayer : ModPlayer
    {
        public bool HasSoulOfInfinity { get; set; }

        public override void ResetEffects() => HasSoulOfInfinity = false;

        public override void PostUpdateEquips()
        {
            if (!HasSoulOfInfinity || Player.dead || Player.ghost || Player.whoAmI != Main.myPlayer)
                return;

            int projectileType = ModContent.ProjectileType<SoulOfInfinityOrbitProjectile>();
            for (int orbit = 0; orbit < 4; orbit++)
            {
                bool found = false;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile projectile = Main.projectile[i];
                    if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == projectileType && (int)projectile.ai[0] == orbit)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    int damage = 400;
                    _ = Projectile.NewProjectile(Player.GetSource_Misc("SoulOfInfinity"), Player.Center, Vector2.Zero, projectileType, damage, 8f, Player.whoAmI, orbit);
                }
            }
        }
    }
}
