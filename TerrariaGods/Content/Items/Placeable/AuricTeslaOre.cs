using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AuricTeslaOre : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/AuricTeslaOre";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Type] = 58;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AuricTeslaOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Purple;
            Item.color = new Color(255, 215, 65); // Golden Auric tint
        }
    }
}
