using Terraria;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Buffs
{
    public class SoulOfNatureBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/SoulOfNatureBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.statLifeMax2 += 40;
            player.lifeRegen += player.ZoneJungle ? 6 : 3;
            player.endurance += player.ZoneJungle ? 0.05f : 0.02f;
        }
    }
}
