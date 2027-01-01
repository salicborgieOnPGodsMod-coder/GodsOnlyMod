using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Buffs;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class OvergrowthPetals : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Materials/OvergrowthPetals";

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 30;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Pink;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<OvergrowthBlessingBuff>(), 36000);
            return true;
        }
    }
}
