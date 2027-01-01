using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Buffs;
using GodsOnlyMod.TerrariaGods.Content.Mounts;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion
{
    public abstract class HellfireExpansionItem : ModItem
    {
        protected abstract string AssetName { get; }
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/MegaExpansion/" + AssetName;
    }

    public class AbyssalBrand : HellfireExpansionItem
    {
        protected override string AssetName => "AbyssalBrand";
        public override void SetDefaults()
        {
            Item.width = 46; Item.height = 46; Item.damage = 86; Item.DamageType = DamageClass.Melee;
            Item.useTime = 22; Item.useAnimation = 22; Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f; Item.value = Item.sellPrice(gold: 18); Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1; Item.autoReuse = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HellstoneBar, 14).AddIngredient(ModContent.ItemType<InfernalCore>(), 5).AddTile(TileID.MythrilAnvil).Register();
    }

    public class CinderfallBow : HellfireExpansionItem
    {
        protected override string AssetName => "CinderfallBow";
        public override void SetDefaults()
        {
            Item.width = 40; Item.height = 64; Item.damage = 64; Item.DamageType = DamageClass.Ranged;
            Item.useTime = 20; Item.useAnimation = 20; Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAmmo = AmmoID.Arrow; Item.shoot = ProjectileID.WoodenArrowFriendly; Item.shootSpeed = 13f;
            Item.knockBack = 4f; Item.value = Item.sellPrice(gold: 12); Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item5; Item.autoReuse = true; Item.noMelee = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ModContent.ItemType<InfernalCore>(), 4).AddTile(TileID.MythrilAnvil).Register();
    }

    public class AstralPulseStaff : HellfireExpansionItem
    {
        protected override string AssetName => "AstralPulseStaff";
        public override void SetDefaults()
        {
            Item.width = 38; Item.height = 54; Item.damage = 72; Item.DamageType = DamageClass.Magic;
            Item.mana = 12; Item.useTime = 24; Item.useAnimation = 24; Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ProjectileID.MagicMissile; Item.shootSpeed = 12f; Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 15); Item.rare = ItemRarityID.Pink; Item.UseSound = SoundID.Item8;
            Item.autoReuse = true; Item.noMelee = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.CrystalShard, 18).AddIngredient(ModContent.ItemType<AstralShard>(), 5).AddTile(TileID.MythrilAnvil).Register();
    }

    public class RiftRepeater : HellfireExpansionItem
    {
        protected override string AssetName => "RiftRepeater";
        public override void SetDefaults()
        {
            Item.width = 48; Item.height = 28; Item.damage = 58; Item.DamageType = DamageClass.Ranged;
            Item.useTime = 11; Item.useAnimation = 22; Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAmmo = AmmoID.Bullet; Item.shoot = ProjectileID.Bullet; Item.shootSpeed = 12f;
            Item.knockBack = 2f; Item.value = Item.sellPrice(gold: 14); Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item41; Item.autoReuse = true; Item.noMelee = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.MythrilBar, 12).AddIngredient(ModContent.ItemType<AstralShard>(), 4).AddTile(TileID.MythrilAnvil).Register();
    }

    public class InfernalSickle : HellfireExpansionItem
    {
        protected override string AssetName => "InfernalSickle";
        public override void SetDefaults()
        {
            Item.width = 28; Item.height = 28; Item.damage = 70; Item.DamageType = DamageClass.Melee;
            Item.useTime = 25; Item.useAnimation = 25; Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ProjectileID.DemonSickle; Item.shootSpeed = 15f; Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 13); Item.rare = ItemRarityID.Pink; Item.UseSound = SoundID.Item1;
            Item.channel = true; Item.noMelee = true; Item.noUseGraphic = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HellstoneBar, 12).AddIngredient(ModContent.ItemType<InfernalCore>(), 4).AddTile(TileID.MythrilAnvil).Register();
    }

    public class VoidglassLance : HellfireExpansionItem
    {
        protected override string AssetName => "VoidglassLance";
        public override void SetDefaults()
        {
            Item.width = 48; Item.height = 48; Item.damage = 92; Item.DamageType = DamageClass.Melee;
            Item.useTime = 28; Item.useAnimation = 28; Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ProjectileID.DemonSickle; Item.shootSpeed = 10f; Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 20); Item.rare = ItemRarityID.Pink; Item.UseSound = SoundID.Item1;
            Item.autoReuse = true; Item.noMelee = true; Item.noUseGraphic = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ModContent.ItemType<AstralShard>(), 7).AddTile(TileID.MythrilAnvil).Register();
    }

    public class CinderheartCharm : HellfireExpansionItem
    {
        protected override string AssetName => "CinderheartCharm";
        public override void SetDefaults()
        {
            Item.width = 32; Item.height = 32; Item.accessory = true; Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Pink;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 6;
            player.GetDamage(DamageClass.Generic) += 0.06f;
            player.fireWalk = true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Obsidian, 12).AddIngredient(ModContent.ItemType<InfernalCore>(), 6).AddTile(TileID.TinkerersWorkbench).Register();
    }

    public class AstralConduit : HellfireExpansionItem
    {
        protected override string AssetName => "AstralConduit";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 34; Item.accessory = true; Item.value = Item.sellPrice(gold: 17);
            Item.rare = ItemRarityID.Pink;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.manaCost -= 0.08f;
            player.manaRegenBonus += 2;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.CrystalShard, 16).AddIngredient(ModContent.ItemType<AstralShard>(), 6).AddTile(TileID.TinkerersWorkbench).Register();
    }

    public class AshenStagWhistle : HellfireExpansionItem
    {
        protected override string AssetName => "AshenStagWhistle";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 30; Item.useTime = 20; Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing; Item.value = Item.sellPrice(gold: 10); Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item79; Item.noMelee = true; Item.mountType = ModContent.MountType<AshenStagMount>();
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ModContent.ItemType<InfernalCore>(), 3).AddTile(TileID.MythrilAnvil).Register();
    }

    public class RiftDrakeBell : HellfireExpansionItem
    {
        protected override string AssetName => "RiftDrakeBell";
        public override void SetDefaults()
        {
            Item.width = 30; Item.height = 30; Item.useTime = 20; Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing; Item.value = Item.sellPrice(gold: 14); Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item79; Item.noMelee = true; Item.mountType = ModContent.MountType<RiftDrakeMount>();
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.SoulofFlight, 12).AddIngredient(ModContent.ItemType<AstralShard>(), 8).AddTile(TileID.MythrilAnvil).Register();
    }

    public abstract class HellfirePotion : HellfireExpansionItem
    {
        protected abstract int BuffType { get; }
        public override void SetDefaults()
        {
            Item.width = 20; Item.height = 28; Item.maxStack = Item.CommonMaxStack; Item.consumable = true;
            Item.useTime = 17; Item.useAnimation = 17; Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3; Item.rare = ItemRarityID.Pink; Item.value = Item.sellPrice(silver: 50);
            Item.buffType = BuffType; Item.buffTime = 60 * 60 * 5; Item.potion = true;
        }
    }

    public class EmberheartPotion : HellfirePotion
    {
        protected override string AssetName => "EmberheartPotion";
        protected override int BuffType => ModContent.BuffType<EmberheartBuff>();
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Hellstone, 2).AddIngredient(ModContent.ItemType<InfernalCore>()).AddTile(TileID.Bottles).Register();
    }

    public class VoidguardElixir : HellfirePotion
    {
        protected override string AssetName => "VoidguardElixir";
        protected override int BuffType => ModContent.BuffType<VoidguardBuff>();
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Obsidian, 2).AddIngredient(ModContent.ItemType<AstralShard>()).AddTile(TileID.Bottles).Register();
    }

    public class StarfallTonic : HellfirePotion
    {
        protected override string AssetName => "StarfallTonic";
        protected override int BuffType => ModContent.BuffType<StarfallBuff>();
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.CrystalShard, 3).AddIngredient(ModContent.ItemType<AstralShard>()).AddTile(TileID.Bottles).Register();
    }

    public abstract class HellfireTempleItem : HellfireExpansionItem
    {
        protected abstract int TileType { get; }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.LightRed;
        }
    }

    public class HellfireTempleBrickItem : HellfireTempleItem
    {
        protected override string AssetName => "HellfireTempleBrickItem";
        protected override int TileType => ModContent.TileType<HellfireTempleBrickTile>();
        public override void AddRecipes() => CreateRecipe(20).AddIngredient(ModContent.ItemType<InfernalCore>()).AddIngredient(ItemID.Hellstone, 5).AddTile(TileID.Hellforge).Register();
    }

    public class HellfireTemplePlatformItem : HellfireTempleItem
    {
        protected override string AssetName => "HellfireTemplePlatformItem";
        protected override int TileType => ModContent.TileType<HellfireTemplePlatformTile>();
        public override void AddRecipes() => CreateRecipe(30).AddIngredient(ModContent.ItemType<HellfireTempleBrickItem>(), 10).Register();
    }

    public class HellfireTempleCrystalItem : HellfireTempleItem
    {
        protected override string AssetName => "HellfireTempleCrystalItem";
        protected override int TileType => ModContent.TileType<HellfireTempleCrystalTile>();
        public override void AddRecipes() => CreateRecipe(5).AddIngredient(ModContent.ItemType<AstralShard>(), 2).AddIngredient(ModContent.ItemType<InfernalCore>()).AddTile(TileID.Hellforge).Register();
    }

    public class HellfireTemplePillarItem : HellfireTempleItem
    {
        protected override string AssetName => "HellfireTemplePillarItem";
        protected override int TileType => ModContent.TileType<HellfireTemplePillarTile>();
        public override void AddRecipes() => CreateRecipe(10).AddIngredient(ModContent.ItemType<HellfireTempleBrickItem>(), 5).AddIngredient(ModContent.ItemType<AstralShard>()).Register();
    }

    public class InfernalCore : HellfireExpansionItem
    {
        protected override string AssetName => "InfernalCore";
        public override void SetDefaults()
        {
            Item.width = 22; Item.height = 22; Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 40); Item.rare = ItemRarityID.LightRed;
        }
        public override void AddRecipes() => CreateRecipe(3).AddIngredient(ItemID.HellstoneBar, 5).AddIngredient(ItemID.Obsidian, 8).AddTile(TileID.Hellforge).Register();
    }

    public class AstralShard : HellfireExpansionItem
    {
        protected override string AssetName => "AstralShard";
        public override void SetDefaults()
        {
            Item.width = 22; Item.height = 22; Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 55); Item.rare = ItemRarityID.LightRed;
        }
        public override void AddRecipes() => CreateRecipe(3).AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.CrystalShard, 10).AddIngredient(ItemID.LunarBar).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class Cinderbomb : HellfireExpansionItem
    {
        protected override string AssetName => "Cinderbomb";
        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.Grenade);
            Item.width = 20; Item.height = 20; Item.damage = 95; Item.knockBack = 6f;
            Item.value = Item.sellPrice(silver: 25); Item.rare = ItemRarityID.Pink;
        }
        public override void AddRecipes() => CreateRecipe(5).AddIngredient(ItemID.Grenade, 5).AddIngredient(ModContent.ItemType<InfernalCore>()).AddTile(TileID.MythrilAnvil).Register();
    }
}
