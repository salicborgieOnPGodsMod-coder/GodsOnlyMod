using Terraria;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Buffs
{
    public class OvergrowthBlessingBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/OvergrowthBlessingBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ZoneJungle)
            {
                player.GetDamage(DamageClass.Generic) += 0.10f;
                player.lifeRegen += 3;
                player.moveSpeed += 0.15f;
            }
            else
            {
                player.GetDamage(DamageClass.Generic) += 0.04f;
            }
        }
    }
}
