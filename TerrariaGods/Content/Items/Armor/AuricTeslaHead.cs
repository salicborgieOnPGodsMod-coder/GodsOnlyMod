using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class AuricTeslaHead : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Armor/AuricTeslaHead";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.defense = 26;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 20);
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<AuricTeslaSuit>() && legs.type == ModContent.ItemType<AuricTeslaLeggings>();

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 12f;
            player.statManaMax2 += 80;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Auric storm: +18% damage, +12% critical chance, +10% endurance and immunity to Electrified";
            player.GetDamage(DamageClass.Generic) += 0.18f;
            player.GetCritChance(DamageClass.Generic) += 12f;
            player.endurance += 0.10f;
            player.buffImmune[BuffID.Electrified] = true;
        }

        public override void AddRecipes() => CreateRecipe()
            .AddIngredient<AuricTeslaBar>(30)
            .AddIngredient(ItemID.LunarBar, 10)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
    }
}
