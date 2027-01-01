using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    [AutoloadEquip(EquipType.Wings)]
    public class CelesticTracers : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Accessory/CelesticTracers";

        public override void SetStaticDefaults()
        {
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(260, 11f, 3f);
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(platinum: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.40f;
            player.GetDamage(DamageClass.Generic) += 0.20f;
            player.noFallDmg = true;
            player.fireWalk = true;
            player.lavaImmune = true;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.FishronWings)
                .AddIngredient<AuricTeslaBar>(25)
                .AddIngredient(ItemID.FragmentStardust, 20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
