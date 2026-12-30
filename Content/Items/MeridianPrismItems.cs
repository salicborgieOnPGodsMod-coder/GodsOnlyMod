using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class MeridianBeacon : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 15);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return NPC.downedMoonlord
                && !MeridianPrismEventSystem.DownedMeridianPrism
                && !MeridianPrismEventSystem.Active
                && !NPC.AnyNPCs(ModContent.NPCType<MeridianPrism>());
        }

        public override bool? UseItem(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                MeridianPrismEventSystem.BeginEvent();
                NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<MeridianPrism>());
            }

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ModContent.ItemType<AetheriumBar>(), 16)
                .AddIngredient(ItemID.FragmentSolar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class MeridianFragment : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.value = Item.buyPrice(silver: 80);
            Item.rare = ItemRarityID.Red;
        }
    }
}
