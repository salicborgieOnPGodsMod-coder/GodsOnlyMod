using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class OldManLockGlobalNPC : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == NPCID.OldMan;
        }

        public override bool? CanChat(NPC npc)
        {
            if (!NPC.downedQueenBee)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    Main.NewText("The Old Man's curse is bound to the jungle! Defeat Queen Bee first.", new Color(255, 180, 60));
                }
                return false;
            }

            return base.CanChat(npc);
        }
    }
}
