using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class AuricTeslaBar : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Materials/AuricTeslaBar";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Type] = 59;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 15);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(255, 220, 70);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<AuricTeslaOre>(6)
                .AddIngredient(ItemID.LunarBar, 1);
#pragma warning disable IDE0058 // Expression value is never used
            recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.YharonDefeated"), () => DownedBossSystem.downedYharonBlazingDragon));
#pragma warning restore IDE0058 // Expression value is never used

            // This bootstrap recipe remains available before the Auric Tesla Anvil is crafted.
#pragma warning disable IDE0058 // Expression value is never used
            recipe.AddTile(TileID.LunarCraftingStation);
#pragma warning restore IDE0058 // Expression value is never used

#pragma warning disable IDE0058 // Expression value is never used
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
