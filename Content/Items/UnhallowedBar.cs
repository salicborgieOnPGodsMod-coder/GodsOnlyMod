using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Content.Items
{
    public class UnhallowedBar : ModItem
    {
        public override string Texture => "GodsOnlyMod/Content/Items/UnhallowedOre";

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.buyPrice(gold: 4);
            Item.rare = ItemRarityID.Yellow;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<UnhallowedOre>(5);
            recipe.AddTile(TileID.AdamantiteForge);
            recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.BossAnnouncements.UnhallowedBarRequiresPlantera"), () => NPC.downedPlantBoss));
            recipe.Register();
        }
    }
}
