using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Tiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class VerdantFang : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = 170;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 7f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.autoReuse = true;
            Item.noMelee = false;
            Item.noUseGraphic = false;
            Item.shoot = ProjectileID.None;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.buyPrice(gold: 8);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<HallowedOre>(), 12)
                .AddIngredient(ItemID.JungleSpores, 30)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

    public class Nullbreaker : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 68;
            Item.height = 68;
            Item.damage = 520;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 10f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.autoReuse = true;
            Item.noMelee = false;
            Item.noUseGraphic = false;
            Item.shoot = ProjectileID.None;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 40);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 20)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class OathOfTheFinalBlow : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 25);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<TrueMeleePlayer>().TrueMeleeDamageBonus += 0.20f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 10)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
