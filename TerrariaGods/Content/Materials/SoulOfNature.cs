using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Buffs;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class SoulOfNature : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Materials/SoulOfNature";

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(8, 4));
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 30;
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Purple;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<SoulOfNatureBuff>(), 36000);
            return true;
        }
    }
}
