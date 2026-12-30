using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class VoidSnailLure : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 24);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override string Texture => "GodsOnlyMod/Content/Items/VoidSnailLure";

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord
                && GodsOnlyWorld.DownedRedlineTitan
                && player.ZoneRockLayerHeight
                && player.GetModPlayer<VoidBiomePlayer>().UndergroundVoidActive
                && player.GetModPlayer<VoidBiomePlayer>().HasVoidDivingSuit
                && !NPC.AnyNPCs(ModContent.NPCType<VoidWormHead>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<VoidWormHead>());

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<MeridianFragment>(), 20)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 20)
                .AddIngredient(ItemID.TruffleWorm)
                .AddIngredient(ItemID.LunarBar, 15)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
