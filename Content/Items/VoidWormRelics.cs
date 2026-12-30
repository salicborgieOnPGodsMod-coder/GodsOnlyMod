using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Content.Items
{
    public class VoidCore : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Terraria.Item.sellPrice(gold: 5);
        }
    }

    public class WormTooth : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 28;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Terraria.Item.sellPrice(gold: 1);
        }
    }

    public class VoidEssence : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Red;
            Item.value = Terraria.Item.sellPrice(silver: 80);
        }
    }

}
