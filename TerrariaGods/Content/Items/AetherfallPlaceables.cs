using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Tiles;

namespace GodsOnlyMod.TerrariaGods.Content.Items
{
    public class AetherglassBlockItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/MegaExpansion/HellfireTempleBrickItem";
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AetherglassBlockTile>());
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Red;
        }
    }

    public class AetherglassWallItem : ModItem
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Items/MegaExpansion/HellfireTempleBrickItem";
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<AetherglassWall>());
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Red;
        }
    }
}
