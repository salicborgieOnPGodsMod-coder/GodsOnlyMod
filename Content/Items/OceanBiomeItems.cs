using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Tiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public abstract class OceanBiomeTileItem : ModItem
    {
        protected abstract int TileType { get; }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.maxStack = 9999;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 10;
            Item.useAnimation = 15;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.consumable = true;
            Item.createTile = TileType;
        }
    }

    public class OceanStoneItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<OceanStoneTile>();
    }

    public class MarianaStoneItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<MarianaStoneTile>();
    }

    public class AncientRuinBrickItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<AncientRuinTile>();
    }

    public class VoidstoneItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<VoidstoneTile>();
    }

    public class VoidDirtItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<VoidDirtTile>();
    }

    public class VoidGrassItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<VoidGrassTile>();
    }

    public class GlowingCoralItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<GlowingCoralTile>();
    }

    public class VoidCrystalItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<VoidCrystalTile>();

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<VoidEssence>(5)
                .AddIngredient(ItemID.CrystalShard, 3)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class VoidGlowTreeItem : OceanBiomeTileItem
    {
        protected override int TileType => ModContent.TileType<VoidGlowTreeTile>();

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<VoidstoneItem>(20)
                .AddIngredient<VoidEssence>(5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class VoidDivingSuit : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 45);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            VoidBiomePlayer biomePlayer = player.GetModPlayer<VoidBiomePlayer>();
            biomePlayer.HasVoidDivingSuit = true;
            player.gills = true;
            player.accFlipper = true;
            player.ignoreWater = true;
            player.statDefense += 12;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<VoidCore>()
                .AddIngredient<VoidEssence>(20)
                .AddIngredient(ItemID.Flipper)
                .AddIngredient(ItemID.GillsPotion, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
