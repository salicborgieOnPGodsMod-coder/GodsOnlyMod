using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Buffs
{
    public class SovereignAscensionBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Lifeforce;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic) += 0.25f;
            player.GetCritChance(DamageClass.Generic) += 15f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.15f;
            player.statDefense += 20;
            player.lifeRegen += 10;
            player.endurance += 0.10f;
        }
    }
}
