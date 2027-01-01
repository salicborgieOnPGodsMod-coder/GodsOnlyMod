using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Accessories;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class RecipeSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup evilBars = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Bar",
                ItemID.DemoniteBar,
                ItemID.CrimtaneBar
            );
            RecipeGroup evilOres = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Ore",
                ItemID.DemoniteOre,
                ItemID.CrimtaneOre
            );
            RecipeGroup evilFossils = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Material",
                ItemID.RottenChunk,
                ItemID.Vertebrae
            );
            RecipeGroup hardmodeBars = new RecipeGroup(
                () => "Adamantite or Titanium Bar",
                ItemID.AdamantiteBar,
                ItemID.TitaniumBar
            );
#pragma warning disable IDE0058 // Expression value is never used
            RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilBars", evilBars);
            RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilOres", evilOres);
            RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilFossils", evilFossils);
            RecipeGroup.RegisterGroup("TerrariaGodsMod:AdamantiteTitaniumBars", hardmodeBars);
#pragma warning restore IDE0058 // Expression value is never used
        }

        public override void PostAddRecipes()
        {
            foreach (Recipe recipe in Main.recipe)
            {
                if (recipe.HasResult(ItemID.WormFood) || recipe.HasResult(ItemID.BloodySpine))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.EyeOfCthulhuDefeated"), () => NPC.downedBoss1));

                if (recipe.HasResult(ItemID.Abeemination))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.EvilBossDefeated"), () => NPC.downedBoss2));

                if (recipe.HasResult(ItemID.MechanicalEye) || recipe.HasResult(ItemID.MechanicalWorm) || recipe.HasResult(ItemID.MechanicalSkull))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.SkeletronDefeated"), () => NPC.downedBoss3));

                if (recipe.HasResult(ItemID.MechanicalEye))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.QueenSlimeDefeated"), () => NPC.downedQueenSlime));
                if (recipe.HasResult(ItemID.MechanicalSkull))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.TwinsDefeated"), () => NPC.downedMechBoss2));

                if (recipe.HasResult(ItemID.MechanicalWorm))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.PrimeDefeated"), () => NPC.downedMechBoss3));

                int unhallowedBar = ModContent.ItemType<UnhallowedBar>();
                if (recipe.HasResult(unhallowedBar) || recipe.HasIngredient(unhallowedBar))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.PlanteraDefeated"), () => NPC.downedPlantBoss));
                if (recipe.HasResult(ItemID.TruffleWorm) || recipe.HasResult(ItemID.EmpressButterfly))
                    _ = recipe.AddCondition(new Condition(Language.GetText("Mods.GodsOnlyMod.TerrariaGods.Conditions.PlanteraDefeated"), () => NPC.downedPlantBoss));

                // Add Calamity Essence of Havoc to BrimstoneCataclysm if Calamity is enabled
                if (recipe.HasResult(ModContent.ItemType<BrimstoneCataclysm>()))
                {
                    if (CrossModLookup.TryFindItem("CalamityMod", "EssenceofHavoc", out int havoc))
#pragma warning disable IDE0058 // Expression value is never used
                        recipe.AddIngredient(havoc, 6);
#pragma warning restore IDE0058 // Expression value is never used
                }

                // Add Thorium Terrarium Core to PrimordialAbyssAegis if Thorium is enabled
                if (recipe.HasResult(ModContent.ItemType<PrimordialAbyssAegis>()))
                {
                    if (CrossModLookup.TryFindItem("ThoriumMod", "TerrariumCore", out int terrariumCore))
#pragma warning disable IDE0058 // Expression value is never used
                        recipe.AddIngredient(terrariumCore, 4);
#pragma warning restore IDE0058 // Expression value is never used
                }
            }
        }
    }
}



