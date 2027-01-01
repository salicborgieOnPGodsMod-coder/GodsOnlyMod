using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class SoulOfWorthy : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.SoulofMight}";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 22;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(255, 240, 120); // Radiant Worthy Gold-White tint
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient<AuricTeslaBar>(10);

            // 1. Soul of Eternity (checks TGodsMod first, then Fargo's Souls if active)
            if (ModContent.TryFind<ModItem>("TerrariaGodsMod/SoulOfEternity", out ModItem localEternity))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(localEternity.Type, 1);
#pragma warning restore IDE0058 // Expression value is never used
            else if (ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo) && fargo.TryFind<ModItem>("EternitySoul", out ModItem fargoEternity))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(fargoEternity.Type, 1);
#pragma warning restore IDE0058 // Expression value is never used

            // 2. Soul of God (checks TGodsMod)
            if (ModContent.TryFind<ModItem>("TerrariaGodsMod/SoulOfGod", out ModItem soulOfGod))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(soulOfGod.Type, 1);
#pragma warning restore IDE0058 // Expression value is never used

            // 3. Cosmilite Bar (checks TGodsMod first, then CalamityMod if active)
            if (ModContent.TryFind<ModItem>("TerrariaGodsMod/CosmiliteBar", out ModItem localCosmilite))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(localCosmilite.Type, 10);
#pragma warning restore IDE0058 // Expression value is never used
            else if (ModLoader.TryGetMod("CalamityMod", out Mod cal) && cal.TryFind<ModItem>("CosmiliteBar", out ModItem calCosmilite))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(calCosmilite.Type, 10);
#pragma warning restore IDE0058 // Expression value is never used

            // 4. Shadowspec Bar (checks TGodsMod first, then CalamityMod if active)
            if (ModContent.TryFind<ModItem>("TerrariaGodsMod/ShadowspecBar", out ModItem localShadowspec))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(localShadowspec.Type, 10);
#pragma warning restore IDE0058 // Expression value is never used
            else if (ModLoader.TryGetMod("CalamityMod", out Mod cal2) && cal2.TryFind<ModItem>("ShadowspecBar", out ModItem calShadowspec))
#pragma warning disable IDE0058 // Expression value is never used
                recipe.AddIngredient(calShadowspec.Type, 10);
#pragma warning restore IDE0058 // Expression value is never used

            #pragma warning disable IDE0058 // Expression value is never used
            recipe.AddTile(ModContent.TileType<AuricTeslaAnvilTile>());

#pragma warning disable IDE0058 // Expression value is never used
            recipe.Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
