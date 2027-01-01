using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class AbyssalCinderLootGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            int cinderType = ModContent.ItemType<Content.Items.Materials.AbyssalCinder>();

            // Wall of Flesh drops 8-14 Abyssal Cinders upon entering Hardmode
            if (npc.type == NPCID.WallofFlesh)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(cinderType, 1, 8, 14));
#pragma warning restore IDE0058 // Expression value is never used
            }

            // Mechanical Bosses drop 10-18 Abyssal Cinders each
            if (npc.type == NPCID.Retinazer || npc.type == NPCID.SkeletronPrime)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(cinderType, 1, 10, 18));
#pragma warning restore IDE0058 // Expression value is never used
            }

            // Plantera drops Abyssal Cinders and Soul of Nature alongside its normal rewards
            if (npc.type == NPCID.Plantera)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(cinderType, 1, 15, 25));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Content.Items.Materials.SoulOfNature>(), 1, 8, 12));
#pragma warning restore IDE0058 // Expression value is never used
            }

            // Moon Lord drops 30-50 Abyssal Cinders
            if (npc.type == NPCID.MoonLordCore)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(cinderType, 1, 30, 50));
#pragma warning restore IDE0058 // Expression value is never used
            }
        }
    }
}
