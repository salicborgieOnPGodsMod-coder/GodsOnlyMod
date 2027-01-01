using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public sealed class TrueMeleeDamageClass : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == DamageClass.Generic)
                return StatInheritanceData.Full;
            if (damageClass == DamageClass.Melee)
                return new StatInheritanceData(1f, 1f, 0f, 1f, 1f);
            return StatInheritanceData.None;
        }

        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            return damageClass == DamageClass.Generic || damageClass == DamageClass.Melee;
        }

        public override bool GetPrefixInheritance(DamageClass damageClass)
        {
            return damageClass == DamageClass.Melee;
        }
    }

    public sealed class CelestiaDamageClass : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == DamageClass.Generic)
                return StatInheritanceData.Full;
            if (damageClass == DamageClass.Melee || damageClass == DamageClass.Magic)
                return new StatInheritanceData(0.5f, 0.5f, 0.5f, 0.5f, 0.5f);
            return StatInheritanceData.None;
        }

        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            return damageClass == DamageClass.Generic
                || damageClass == DamageClass.Melee
                || damageClass == DamageClass.Magic;
        }

        public override bool GetPrefixInheritance(DamageClass damageClass)
        {
            return damageClass == DamageClass.Melee;
        }
    }

    public sealed class VanillaTrueMeleeGlobalItem : GlobalItem
    {
        public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (item.ModItem != null
                || item.damage <= 0
                || item.DamageType != DamageClass.Melee
                || item.noMelee
                || item.shoot != ProjectileID.None
                || item.pick > 0
                || item.axe > 0
                || item.hammer > 0)
                return;

            TrueMeleePlayer trueMeleePlayer = player.GetModPlayer<TrueMeleePlayer>();
            modifiers.SourceDamage *= 1.15f + trueMeleePlayer.TrueMeleeDamageBonus;
            modifiers.CritDamage += 0.10f;
        }
    }
}
