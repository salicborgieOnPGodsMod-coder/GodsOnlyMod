using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Items
{
    public class StarterCache : ModItem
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
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Blue;
            Item.consumable = true;
            Item.value = Item.buyPrice(silver: 50);
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ItemID.Wood, 1, 100, 100));
            itemLoot.Add(ItemDropRule.Common(ItemID.StoneBlock, 1, 100, 100));
            itemLoot.Add(ItemDropRule.Common(ItemID.Torch, 1, 30, 30));
            itemLoot.Add(ItemDropRule.Common(ItemID.Rope, 1, 100, 100));
            itemLoot.Add(ItemDropRule.Common(ItemID.HealingPotion, 1, 5, 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.RecallPotion, 1, 3, 3));
            itemLoot.Add(ItemDropRule.Common(ItemID.Gel, 1, 25, 25));
            itemLoot.Add(ItemDropRule.Common(ItemID.Bomb, 1, 5, 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.CopperPickaxe, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.IronBroadsword, 1));
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Chest, 1)
                .AddIngredient(ItemID.Wood, 20)
                .AddIngredient(ItemID.Gel, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
