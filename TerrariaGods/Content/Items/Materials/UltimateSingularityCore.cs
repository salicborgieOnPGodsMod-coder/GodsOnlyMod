using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Materials
{
    public class UltimateSingularityCore : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Materials/UltimateSingularityCore";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(platinum: 3);
            Item.rare = ItemRarityID.Purple;
            Item.material = true;
            Item.color = new Color(182, 102, 255);
        }
    }
}
