using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Tiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class AetherheartCharm : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Items/StarforgedHeartguard";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 20);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.GetCritChance(DamageClass.Generic) += 6f;
            player.lifeRegen += 2;
        }
    }

    public class AetherfallBeacon : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Items/SovereignSigil";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 5);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord && !AetherfallEventSystem.Active && !AetherfallEventSystem.DownedAetherfall;
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                AetherfallEventSystem.BeginEvent();

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentStardust, 8)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddIngredient(ItemID.FragmentVortex, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class AetherfallBlockItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Tiles/AetheriumOreTile";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AetherfallPrismTile>());
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(silver: 30);
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient(ItemID.LunarBar)
                .AddIngredient(ItemID.Glass, 2)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class AetherfallWallItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Items/AetheriumBar";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<AetherfallPrismWall>());
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(silver: 12);
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient(ItemID.LunarBar)
                .AddIngredient(ItemID.Glass, 2)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
