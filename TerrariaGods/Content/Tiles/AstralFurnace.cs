using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class AstralFurnace : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/AstralFurnace";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.addTile(Type);
            AdjTiles = new int[] { TileID.AdamantiteForge };
            DustType = DustID.PurpleCrystalShard;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(135, 92, 205), Language.GetText("MapObject.Furnace"));
            RegisterItemDrop(ModContent.ItemType<AstralFurnaceItem>());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.28f;
            g = 0.12f;
            b = 0.55f;
        }
    }
}
