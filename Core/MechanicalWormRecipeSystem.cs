using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public class MechanicalWormRecipeSystem : ModSystem
    {
        public override void PostAddRecipes()
        {
            foreach (Recipe recipe in Main.recipe)
            {
                if (recipe.HasResult(ItemID.MechanicalWorm))
                    recipe.AddIngredient(ItemID.SoulofFright, 10);
            }
        }
    }
}
