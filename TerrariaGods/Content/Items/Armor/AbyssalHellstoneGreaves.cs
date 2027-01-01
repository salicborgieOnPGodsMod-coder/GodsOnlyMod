using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Armor
{
    public class AbyssalHellstoneGreaves : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Armor/Brimflame/BrimflameBoots"))
                    return "CalamityMod/Items/Armor/Brimflame/BrimflameBoots";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaGreaves"))
                    return "ThoriumMod/Items/Magma/MagmaGreaves";

                return "Terraria/Images/Item_" + ItemID.MoltenGreaves;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 12;
            Item.legSlot = ArmorIDs.Legs.MoltenGreaves;
            Item.color = new Color(235, 65, 155);
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.20f;
            player.GetCritChance(DamageClass.Generic) += 8f;
        }

        public override void AddRecipes()
        {
#pragma warning disable IDE0058 // Expression value is never used
            CreateRecipe()
                .AddIngredient(ItemID.LavaBucket, 2)
                .AddIngredient(ItemID.Obsidian, 20)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 12)
                .AddTile(TileID.Hellforge)
                .Register();
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
