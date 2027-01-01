using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    public class CosmicGauntlet : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Accessory/CosmicGauntlet";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.accessory = true;
            Item.defense = 12;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(platinum: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.25f;
            player.GetCritChance(DamageClass.Melee) += 20f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.30f;
            player.magmaStone = true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.FireGauntlet)
                .AddIngredient<CosmicSingularityCore>()
                .AddIngredient<AuricTeslaBar>(20)
                .AddIngredient<AbyssalCinder>(25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
