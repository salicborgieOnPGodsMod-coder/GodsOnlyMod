using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AbyssalHellstoneBar : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/AbyssalHellstoneBar";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AbyssalHellstoneBarTile>());
            Item.width = 20;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.LightRed;
            Item.color = new Color(235, 60, 160);
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalHellstoneOre>(), 3)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 1)
                .AddTile(TileID.Hellforge)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
