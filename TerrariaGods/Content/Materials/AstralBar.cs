using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class AstralBar : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Materials/AstralBar";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 3);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(166, 112, 255);
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<AstralOre>(3)
                .AddTile(ModContent.TileType<AstralFurnace>())
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
