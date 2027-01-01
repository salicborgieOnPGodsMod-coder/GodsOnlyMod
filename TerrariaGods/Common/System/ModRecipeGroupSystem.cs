using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class ModRecipeGroupsSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup evilFossils = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Fossil",
                ItemID.RottenChunk,
                ItemID.Vertebrae
            );
#pragma warning disable IDE0058 // Expression value is never used
            RecipeGroup.RegisterGroup("TerrariaGodsMod:EvilFossils", evilFossils);
#pragma warning restore IDE0058 // Expression value is never used

            RecipeGroup adamantiteTitanium = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.AdamantiteBar)}",
                ItemID.AdamantiteBar,
                ItemID.TitaniumBar
            );
#pragma warning disable IDE0058 // Expression value is never used
            RecipeGroup.RegisterGroup("TerrariaGodsMod:AdamantiteTitaniumBars", adamantiteTitanium);
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
