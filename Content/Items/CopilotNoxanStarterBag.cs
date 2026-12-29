using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Items
{
    public class CopilotNoxanStarterBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Orange;
            Item.consumable = true;
            Item.value = 0;
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ItemID.Wood, 1, 200, 200));
            itemLoot.Add(ItemDropRule.Common(ItemID.StoneBlock, 1, 150, 150));
            itemLoot.Add(ItemDropRule.Common(ItemID.Torch, 1, 99, 99));
            itemLoot.Add(ItemDropRule.Common(ItemID.Rope, 1, 150, 150));
            itemLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 1, 10, 10));
            itemLoot.Add(ItemDropRule.Common(ItemID.RecallPotion, 1, 10, 10));
            itemLoot.Add(ItemDropRule.Common(ItemID.MiningPotion, 1, 5, 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.SwiftnessPotion, 1, 5, 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.IronskinPotion, 1, 5, 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.LesserManaPotion, 1, 20, 20));
            itemLoot.Add(ItemDropRule.Common(ItemID.LifeCrystal, 1, 3, 3));
            itemLoot.Add(ItemDropRule.Common(ItemID.WorkBench, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.Furnace, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.IronAnvil, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.CopperPickaxe, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.WoodenSword, 1));

            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity)
                && calamity.TryFind<ModItem>("WulfrumScrap", out ModItem wulfrumScrap))
                itemLoot.Add(ItemDropRule.Common(wulfrumScrap.Type, 1, 25, 25));

            if (ModLoader.TryGetMod("ThoriumMod", out Mod thorium)
                && thorium.TryFind<ModItem>("ThoriumOre", out ModItem thoriumOre))
                itemLoot.Add(ItemDropRule.Common(thoriumOre.Type, 1, 10, 10));
        }
    }
}
