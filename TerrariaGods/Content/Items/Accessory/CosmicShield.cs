using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    public class CosmicShield : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Accessory/CosmicShield";

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 40;
            Item.accessory = true;
            Item.defense = 18;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(platinum: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += 0.25f;
            player.statLifeMax2 += 250;
            player.noKnockback = true;
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.CursedInferno] = true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.AnkhShield)
                .AddIngredient<CosmicSingularityCore>()
                .AddIngredient<AuricTeslaBar>(20)
                .AddIngredient<AbyssalCinder>(30)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
