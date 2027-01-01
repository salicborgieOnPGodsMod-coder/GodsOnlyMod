using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class VanillaRecipeReworkSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {



            {
                RecipeGroup evilFossils = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Fossil",
                    ItemID.RottenChunk,
                    ItemID.Vertebrae
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilFossil", evilFossils);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilFossils", evilFossils);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup evilOres = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.DemoniteOre)}",
                    ItemID.DemoniteOre,
                    ItemID.CrimtaneOre
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilOre", evilOres);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilOres", evilOres);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup evilBars = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.DemoniteBar)}",
                    ItemID.DemoniteBar,
                    ItemID.CrimtaneBar
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilBar", evilBars);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilBars", evilBars);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup evilScaleOrTissue = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Scale or Tissue",
                    ItemID.ShadowScale,
                    ItemID.TissueSample
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilScaleOrTissue", evilScaleOrTissue);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup demoniteBars = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.DemoniteBar)}",
                    ItemID.DemoniteBar,
                    ItemID.CrimtaneBar
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:DemoniteBar", demoniteBars);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:DemoniteBars", demoniteBars);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup crimtaneBars = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.CrimtaneBar)}",
                    ItemID.CrimtaneBar,
                    ItemID.DemoniteBar
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:CrimtaneBar", crimtaneBars);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:CrimtaneBars", crimtaneBars);
#pragma warning restore IDE0058 // Expression value is never used

                RecipeGroup adamantiteTitanium = new RecipeGroup(
                    () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.AdamantiteBar)}",
                    ItemID.AdamantiteBar,
                    ItemID.TitaniumBar
                );
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:AdamantiteTitaniumBar", adamantiteTitanium);
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
                RecipeGroup.RegisterGroup("TerrariaGodsMod:AdamantiteTitaniumBars", adamantiteTitanium);
#pragma warning restore IDE0058 // Expression value is never used
            }
        }

        public override void PostAddRecipes()
        {
            int abyssalCinder = ModContent.ItemType<AbyssalCinder>();
            int hellfireSword = ModContent.ItemType<HellfireGreatsword>();

            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe.HasResult(ItemID.HellstoneBar) &&
                    recipe.HasIngredient(ItemID.Hellstone) && recipe.HasIngredient(ItemID.Obsidian))
                {
                    recipe.RemoveIngredient(ItemID.Hellstone);
                    recipe.RemoveIngredient(ItemID.Obsidian);
                    recipe.AddIngredient(ItemID.Hellstone, 6);
                    recipe.AddIngredient(ItemID.Obsidian, 5);
                }

                if (recipe.HasResult(ItemID.DemoniteBar) && recipe.HasIngredient(ItemID.DemoniteOre))
                {
                    recipe.RemoveIngredient(ItemID.DemoniteOre);
                    recipe.AddIngredient(ItemID.DemoniteOre, 8);
                    recipe.AddRecipeGroup("TerrariaGodsMod:EvilScaleOrTissue", 1);
                }

                if (recipe.HasResult(ItemID.CrimtaneBar) && recipe.HasIngredient(ItemID.CrimtaneOre))
                {
                    recipe.RemoveIngredient(ItemID.CrimtaneOre);
                    recipe.AddIngredient(ItemID.CrimtaneOre, 8);
                    recipe.AddRecipeGroup("TerrariaGodsMod:EvilScaleOrTissue", 1);
                }

                if (recipe.HasResult(ItemID.MechanicalWorm))
                    AddIngredientSafe(recipe, ItemID.SoulofFright, 5);
                // 1. Night's Edge
                if (recipe.HasResult(ItemID.NightsEdge))
                {
                    AddIngredientSafe(recipe, ItemID.BeeWax, 12);
                    AddIngredientSafe(recipe, ItemID.EnchantedSword, 1);
                    AddIngredientSafe(recipe, ItemID.FieryGreatsword, 1);
                    AddIngredientSafe(recipe, ItemID.Bone, 25);
                }

                // 2. Terra Blade
                if (recipe.HasResult(ItemID.TerraBlade))
                {
                    AddIngredientSafe(recipe, ItemID.ChlorophyteBar, 12);
                    AddIngredientSafe(recipe, ItemID.Ectoplasm, 10);
                    AddIngredientSafe(recipe, abyssalCinder, 15);
                    AddIngredientSafe(recipe, ItemID.Excalibur, 3);
                    AddIngredientSafe(recipe, ItemID.BrokenHeroSword, 2);
                }

                // 3. Ankh Shield
                if (recipe.HasResult(ItemID.AnkhShield))
                {
                    AddIngredientSafe(recipe, ItemID.HallowedBar, 10);
                    AddIngredientSafe(recipe, ItemID.SoulofMight, 5);
                    AddIngredientSafe(recipe, ItemID.SoulofSight, 5);
                    AddIngredientSafe(recipe, ItemID.SoulofFright, 5);
                    AddIngredientSafe(recipe, abyssalCinder, 10);
                    AddIngredientSafe(recipe, ItemID.SoulofNight, 18);
                    AddIngredientSafe(recipe, ItemID.SoulofLight, 18);
                }

                // 4. Zenith
                if (recipe.HasResult(ItemID.Zenith))
                {
                    AddIngredientSafe(recipe, hellfireSword, 1);
                    AddIngredientSafe(recipe, abyssalCinder, 20);
                    AddIngredientSafe(recipe, ItemID.LunarBar, 20);
                    AddIngredientSafe(recipe, ItemID.FragmentSolar, 22);
                    AddIngredientSafe(recipe, ItemID.FragmentVortex, 22);
                    AddIngredientSafe(recipe, ItemID.FragmentNebula, 22);
                    AddIngredientSafe(recipe, ItemID.FragmentStardust, 22);
                    AddIngredientSafe(recipe, ItemID.SoulofMight, 10);
                    AddIngredientSafe(recipe, ItemID.SoulofSight, 10);
                    AddIngredientSafe(recipe, ItemID.SoulofFright, 10);
                    AddIngredientSafe(recipe, ModContent.ItemType<SoulOfNature>(), 10);
                }
            }
        }

        private static void AddIngredientSafe(Recipe recipe, int itemID, int stack)
        {
            if (itemID > 0 && !recipe.HasIngredient(itemID))
            {
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(itemID, stack);
#pragma warning restore IDE0058 // Expression value is never used
            }
        }
    }
}

