using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class HardmodeOreProgressionGlobalTile : GlobalTile
    {
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (type == TileID.Cobalt || type == TileID.Palladium)
                return NPC.downedMechBoss2;

            if (type == TileID.Mythril || type == TileID.Orichalcum)
                return NPC.downedMechBoss3;

            if (type == TileID.Adamantite || type == TileID.Titanium)
                return NPC.downedMechBoss1;

            return true;
        }
    }
}
