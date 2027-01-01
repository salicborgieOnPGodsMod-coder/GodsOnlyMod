using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Material;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    public abstract class InfinitySoulPart : ModItem
    {
        protected abstract int IconItem { get; }
        protected abstract Color Tint { get; }

        public override string Texture => "Terraria/Images/Item_" + IconItem;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 50);
            Item.material = true;
            Item.color = Tint;
        }
    }

    public class InfiniteEmber : InfinitySoulPart
    {
        protected override int IconItem => ItemID.SoulofFright;
        protected override Color Tint => new Color(255, 105, 80);

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AbyssalCinder>(25)
            .AddIngredient<AstralBar>(24)
            .AddIngredient<ElectricBar>(24)
            .AddIngredient<AbyssalHellstoneBar>(24)
            .AddIngredient(ItemID.LunarBar, 25)
            .AddIngredient(ItemID.FragmentSolar, 25)
            .AddIngredient(ItemID.FragmentNebula, 25)
            .AddIngredient(ItemID.FragmentVortex, 25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public class InfiniteStar : InfinitySoulPart
    {
        protected override int IconItem => ItemID.FallenStar;
        protected override Color Tint => new Color(110, 190, 255);

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AuricTeslaBar>(25)
            .AddIngredient<AbyssalSoulCore>(24)
            .AddIngredient<InfernalCore>(24)
            .AddIngredient<AstralShard>(24)
            .AddIngredient(ItemID.FragmentStardust, 25)
            .AddIngredient(ItemID.Ectoplasm, 25)
            .AddIngredient(ItemID.LunarBar, 25)
            .AddIngredient(ItemID.SoulofMight, 25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public class InfiniteVoid : InfinitySoulPart
    {
        protected override int IconItem => ItemID.SoulofNight;
        protected override Color Tint => new Color(150, 100, 255);

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AbyssalCinder>(24)
            .AddIngredient<AstralBar>(25)
            .AddIngredient<ElectricBar>(24)
            .AddIngredient<AbyssalHellstoneBar>(24)
            .AddIngredient(ItemID.SoulofSight, 25)
            .AddIngredient(ItemID.SoulofFright, 25)
            .AddIngredient(ItemID.HallowedBar, 25)
            .AddIngredient(ItemID.FallenStar, 25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }

    public class InfiniteGod : InfinitySoulPart
    {
        protected override int IconItem => ItemID.FragmentNebula;
        protected override Color Tint => new Color(255, 220, 100);

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AuricTeslaBar>(24)
            .AddIngredient<AbyssalSoulCore>(24)
            .AddIngredient<InfernalCore>(25)
            .AddIngredient<AstralShard>(24)
            .AddIngredient(ItemID.PinkGel, 25)
            .AddIngredient(ItemID.CrystalShard, 25)
            .AddIngredient(ItemID.SoulofFlight, 25)
            .AddIngredient(ItemID.Obsidian, 25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
