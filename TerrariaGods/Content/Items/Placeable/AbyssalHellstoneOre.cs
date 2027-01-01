using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AbyssalHellstoneOre : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/AbyssalHellstoneOre";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AbyssalHellstoneTile>());
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.Orange;
            Item.color = new Color(225, 55, 160);
        }
    }
}
