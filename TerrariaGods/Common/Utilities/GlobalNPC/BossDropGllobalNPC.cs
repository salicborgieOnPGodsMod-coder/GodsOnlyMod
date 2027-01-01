using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class BossDropGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.WallofFlesh)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 10, 18));
#pragma warning restore IDE0058 // Expression value is never used
            }
            else if (npc.type == NPCID.MoonLordCore)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 25, 40));
#pragma warning restore IDE0058 // Expression value is never used
            }
        }
    }
}
