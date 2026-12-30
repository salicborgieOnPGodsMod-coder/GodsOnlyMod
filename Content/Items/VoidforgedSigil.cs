using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.Items
{
    public class VoidforgedSigil : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 36;
            Item.maxStack = 20;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 35);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player)
        {
            return GodsOnlyWorld.DownedStarforgedWorm
                && !VoidforgedTriarchySystem.DownedTriarchy
                && VoidforgedTriarchySystem.Stage == VoidforgedTriarchySystem.Idle
                && !NPC.AnyNPCs(ModContent.NPCType<VoidforgedAxiom>())
                && !NPC.AnyNPCs(ModContent.NPCType<VoidforgedVantor>())
                && !NPC.AnyNPCs(ModContent.NPCType<VoidforgedSeraphel>());
        }

        public override bool? UseItem(Player player)
        {
            if (!VoidforgedTriarchySystem.BeginEncounter(player))
                return false;

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarforgedScale>(30)
                .AddIngredient<VoidCore>()
                .AddIngredient<MeridianFragment>(20)
                .AddIngredient(ItemID.LunarBar, 30)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class VoidforgedCore : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 2);
        }
    }
}
