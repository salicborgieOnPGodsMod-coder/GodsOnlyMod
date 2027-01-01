using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Weapons
{
    public class HallowedPickaxe : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Weapons/HallowedPickaxe";

        public override void SetDefaults()
        {
            Item.damage = 95;
            Item.DamageType = DamageClass.Melee;
            Item.width = 42;
            Item.height = 42;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Pink;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.pick = 200;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<HallowedOre>(20)
                .AddRecipeGroup("TerrariaGodsMod:AdamantiteTitaniumBars", 12)
                .AddIngredient(ItemID.HallowedBar, 15)
                .AddIngredient(ItemID.SoulofMight, 15)
                .AddIngredient(ItemID.SoulofLight, 20)
                .AddIngredient(ItemID.SoulofNight, 20)
                .AddIngredient<OvergrowthPetals>(15)
                .AddIngredient<SoulOfNature>(10)
                .AddTile(TileID.MythrilAnvil);
#pragma warning disable IDE0058 // Expression value is never used
            recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.PlanteraDefeated"), () => NPC.downedPlantBoss));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
