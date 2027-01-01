using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class MarianaTrenchStoneBlockItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/MarianaTrenchStoneBlockItem";
        public override void SetDefaults() => Item.DefaultToPlaceableTile(ModContent.TileType<MarianaTrenchStoneTile>());
    }

    public class VoidDepthStoneBlockItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidDepthStoneBlockItem";
        public override void SetDefaults() => Item.DefaultToPlaceableTile(ModContent.TileType<VoidDepthStoneTile>());
    }

    public class VoidOre : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidOre";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<VoidOreTile>());
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 2);
        }
    }

    public class MarianaScale : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/MarianaScale";

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 20);
        }
    }

    public class VoidScale : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidScale";

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(silver: 35);
        }
    }

    public class MarianaTrenchDivingSuit : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/MarianaTrenchDivingSuit";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 8);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.gills = true;
            player.accFlipper = true;
            player.ignoreWater = true;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ItemID.DivingHelmet)
                .AddIngredient(ItemID.SharkFin, 8)
                .AddIngredient<MarianaScale>(15)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    public class VoidDepthsDivingSuit : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidDepthsDivingSuit";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 15);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.gills = true;
            player.accFlipper = true;
            player.ignoreWater = true;
            player.GetDamage(DamageClass.Generic) += 0.05f;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ItemID.DivingHelmet)
                .AddIngredient<VoidScale>(20)
                .AddIngredient<VoidOre>(15)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    public class MarianaTrident : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/MarianaTrident";

        public override void SetDefaults()
        {
            Item.damage = 112;
            Item.DamageType = DamageClass.Melee;
            Item.width = 52;
            Item.height = 52;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<MarianaScale>(24)
                .AddIngredient<MarianaTrenchStoneBlockItem>(18)
                .AddIngredient(ItemID.SharkFin, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    public class VoidDepthSpear : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidDepthSpear";

        public override void SetDefaults()
        {
            Item.damage = 184;
            Item.DamageType = DamageClass.Melee;
            Item.width = 58;
            Item.height = 58;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<VoidOre>(25)
                .AddIngredient<VoidScale>(20)
                .AddIngredient<VoidDepthStoneBlockItem>(15)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    public class MarianaPearlCharm : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/MarianaPearlCharm";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 6);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.gills = true;
            if (player.wet)
            {
                player.statDefense += 5;
                player.lifeRegen += 2;
            }
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<MarianaScale>(15)
                .AddIngredient<MarianaTrenchStoneBlockItem>(10)
                .AddIngredient(ItemID.Coral, 8)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    public class VoidPressureCore : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Ocean/VoidPressureCore";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 10);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.gills = true;
            player.ignoreWater = true;
            player.GetDamage(DamageClass.Generic) += 0.04f;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient<VoidScale>(18)
                .AddIngredient<VoidOre>(12)
                .AddIngredient<VoidDepthStoneBlockItem>(12)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
