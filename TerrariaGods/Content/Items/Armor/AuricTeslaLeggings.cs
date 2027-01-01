using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class AuricTeslaLeggings : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Armor/AuricTeslaLeggings";

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 24;
            Item.defense = 30;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 25);
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.18f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.10f;
            player.jumpSpeedBoost += 2f;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AuricTeslaBar>(40)
            .AddIngredient(ItemID.LunarBar, 12)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
