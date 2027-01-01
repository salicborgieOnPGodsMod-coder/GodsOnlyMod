using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Tiles;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using Terraria.Localization;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    // 1. Electric Ore (Dropped by Tyrant Warrior!)
    public class ElectricOre : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/ElectricOre";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ElectricOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 45);
            Item.color = new Color(40, 170, 255);
        }
    }

    // 2. Electric Bar (Smelted from Electric Ore + Abyssal Cinders)+ 3 vanilla bars 10 and 14
    public class ElectricBar : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/ElectricBar";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ElectricBarTile>());
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
            Item.color = new Color(65, 185, 255);
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            Recipe recipe = CreateRecipe(2)
                .AddIngredient(ModContent.ItemType<ElectricOre>(), 3)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 1)
                .AddIngredient(ItemID.HellstoneBar, 14)
                .AddIngredient(ItemID.DemoniteBar, 10)
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddTile(ModContent.TileType<ElectriciteForgeTile>());
            recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.TyrantWarriorDefeated"), () => DownedBossSystem.downedTyrantWarrior));
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
