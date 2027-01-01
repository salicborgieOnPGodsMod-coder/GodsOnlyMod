using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class UnhallowedBar : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.HallowedBar;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.LightPurple;
            Item.color = new Microsoft.Xna.Framework.Color(170, 70, 220);
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<UnhallowedOre>(4)
                .AddIngredient(ItemID.SoulofFright, 2)
                .AddTile(TileID.AdamantiteForge)
                .AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.PlanteraDefeated"), () => NPC.downedPlantBoss))
                .Register();
        }
    }
}
