using Terraria;
using Terraria.GameContent.ItemDropRules;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class HardmodeBossGlobalNPC : GlobalNPC
    {
        public override void SetDefaults(NPC npc)
        {
            if (ModLoader.TryGetMod("GodsOnlyMod", out _))
                return;

            switch (npc.type)
            {
                case NPCID.Plantera:
                case NPCID.PlanterasHook:
                case NPCID.PlanterasTentacle:
                    npc.lifeMax = (int)(npc.lifeMax * 2.55f);
                    npc.damage = (int)(npc.damage * 1.7f);
                    npc.defense += 25;
                    break;

                case NPCID.Golem:
                case NPCID.GolemHead:
                case NPCID.GolemHeadFree:
                case NPCID.GolemFistLeft:
                case NPCID.GolemFistRight:
                    npc.lifeMax = (int)(npc.lifeMax * 2.60f);
                    npc.damage = (int)(npc.damage * 1.90f);
                    npc.defense += 40;
                    break;

                case NPCID.DukeFishron:
                case NPCID.HallowBoss: // Empress of Light
                    npc.lifeMax = (int)(npc.lifeMax * 2.60f);
                    npc.damage = (int)(npc.damage * 1.75f);
                    npc.defense += 20;
                    break;

                case NPCID.CultistBoss:
                    npc.lifeMax = (int)(npc.lifeMax * 2.90f);
                    npc.damage = (int)(npc.damage * 1.85f);
                    npc.defense += 25;
                    break;

                case NPCID.MoonLordCore:
                case NPCID.MoonLordHead:
                case NPCID.MoonLordHand:
                    npc.lifeMax = (int)(npc.lifeMax * 3.75f);
                    npc.damage = (int)(npc.damage * 2.5f);
                    npc.defense += 60;
                    break;
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (ModLoader.TryGetMod("GodsOnlyMod", out _))
                return;

            if (npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism ||
                npc.type == NPCID.SkeletronPrime || npc.type == NPCID.TheDestroyer)
            {
                npcLoot.RemoveWhere(rule =>
                    rule is CommonDrop drop && drop.itemId == ItemID.HallowedBar);
            }

            if (npc.type == NPCID.Plantera)
                npcLoot.Add(ItemDropRule.Common(ItemID.HallowedBar, 1, 20, 35));
        }
    }

    public class HardmodeBossBagGlobalItem : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (ModLoader.TryGetMod("GodsOnlyMod", out _))
                return;

            if (item.type == ItemID.TwinsBossBag || item.type == ItemID.SkeletronPrimeBossBag || item.type == ItemID.DestroyerBossBag)
                itemLoot.RemoveWhere(rule => rule is CommonDrop drop && drop.itemId == ItemID.HallowedBar);

            if (item.type == ItemID.DestroyerBossBag)
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnhallowedBar>(), 167));
        }
    }
}


