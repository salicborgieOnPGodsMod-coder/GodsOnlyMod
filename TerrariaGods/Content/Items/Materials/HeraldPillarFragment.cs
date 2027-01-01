using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class HeraldPillarFragment : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Materials/HeraldPillarFragment";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Purple;
            Item.material = true;
            Item.color = new Color(210, 78, 160);
        }
    }
}
