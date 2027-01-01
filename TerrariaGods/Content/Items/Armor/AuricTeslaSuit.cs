using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class AuricTeslaSuit : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Armor/AuricTeslaSuit";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 28;
            Item.defense = 38;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 30);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.endurance += 0.08f;
            player.statLifeMax2 += 100;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AuricTeslaBar>(50)
            .AddIngredient(ItemID.LunarBar, 15)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
