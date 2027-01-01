using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AuricTeslaAnvilItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/AuricTeslaAnvil";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 28;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<AuricTeslaAnvilTile>();
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<AuricTeslaBar>(30)
                .AddIngredient(ItemID.LunarBar, 20)
                .AddIngredient(ItemID.FragmentSolar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
