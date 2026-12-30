using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Content.Items
{
    public class UnhallowedOre : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<UnhallowedOreTile>());
            Item.maxStack = 9999;
            Item.value = Item.buyPrice(silver: 60);
            Item.rare = ItemRarityID.LightRed;
        }
    }

    public class HallowedOre : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<HallowedOreTile>());
            Item.maxStack = 9999;
            Item.value = Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Yellow;
        }

        public override void AddRecipes()
        {
            Recipe.Create(ItemID.HallowedBar)
                .AddIngredient(ModContent.ItemType<HallowedOre>(), 5)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}
