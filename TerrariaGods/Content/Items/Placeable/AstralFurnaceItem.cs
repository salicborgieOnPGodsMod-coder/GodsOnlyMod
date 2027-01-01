using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AstralFurnaceItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/AstralFurnaceItem";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AstralFurnace>());
            Item.width = 48;
            Item.height = 32;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Purple;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient<AstralOre>(20)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
