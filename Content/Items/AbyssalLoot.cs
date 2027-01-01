using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class TrenchScale : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(silver: 90);
        }
    }

    public class AbyssalFang : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 58;
            Item.damage = 480;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 9f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.autoReuse = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 42);
            Item.UseSound = SoundID.Item1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrenchScale>(18)
                .AddIngredient<VoidEssence>(10)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class AbyssalTideLure : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 25);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord
                && player.GetModPlayer<VoidBiomePlayer>().OceanBelowActive
                && !NPC.AnyNPCs(ModContent.NPCType<AbyssalDuke>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<AbyssalDuke>());
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrenchScale>(12)
                .AddIngredient<VoidEssence>(8)
                .AddIngredient(ItemID.TruffleWorm)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
