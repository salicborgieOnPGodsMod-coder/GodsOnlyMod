using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Tiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class AetheriumOre : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AetheriumOreTile>());
            Item.maxStack = 9999;
            Item.value = Item.buyPrice(silver: 80);
            Item.rare = ItemRarityID.Cyan;
        }
    }

    public class AetheriumBar : ModItem
    {
        
        
            public override string Texture => "GodsOnlyMod/Content/Items/AetheriumBar";

            public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 18;
            Item.maxStack = 9999;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.Red;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AetheriumOre>(), 4)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }

    public class AetheriumBlade : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.damage = 180;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 8f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 20);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
