using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Players;

namespace GodsOnlyMod.TerrariaGods.Content.Buffs
{
    public class CosmicGodsPresenceBuff : ModBuff
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Buffs/CosmicGodsPresenceBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            CosmicGodsPlayer presence = player.GetModPlayer<CosmicGodsPlayer>();
            player.statDefense += presence.NearbyThreatStacks * 2;
            player.GetDamage(DamageClass.Generic) += presence.BossNearby ? 0.06f : presence.NearbyThreatStacks * 0.01f;

            if (Main.rand.NextBool(8))
            {
                Dust mote = Dust.NewDustDirect(player.position, player.width, player.height, DustID.PurpleTorch, 0f, -0.5f, 130, new Color(186, 113, 255), 0.8f);
                mote.noGravity = true;
            }
        }
    }
}
