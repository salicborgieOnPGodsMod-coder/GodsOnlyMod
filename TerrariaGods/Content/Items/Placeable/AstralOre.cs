using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items.Placeable
{
    public class AstralOre : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/Placeable/AstralOre";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AstralOreTile>());
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(silver: 75);
            Item.color = new Color(154, 99, 255);
        }
    }
}
