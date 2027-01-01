using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public class TrueMeleePlayer : ModPlayer
    {
        public float TrueMeleeDamageBonus { get; set; }

        public override void ResetEffects()
        {
            TrueMeleeDamageBonus = 0f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Item weapon = Player.HeldItem;
            if (weapon.damage <= 0 || weapon.DamageType != ModContent.GetInstance<TrueMeleeDamageClass>() || weapon.noMelee || weapon.shoot != ProjectileID.None)
                return;

            modifiers.SourceDamage *= 1.15f + TrueMeleeDamageBonus;
            modifiers.CritDamage += 0.10f;
        }
    }
}
