using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Accessory
{
    public class AetherfallMantle : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/MegaExpansion/CinderheartCharm";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 8;
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.lifeRegen += 2;
            player.fireWalk = true;
        }
    }
}
