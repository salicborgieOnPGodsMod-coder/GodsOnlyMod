using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class AuricTeslaAnvilTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/AuricTeslaAnvilTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(238, 190, 64), CreateMapEntryName());
            DustType = DustID.GoldFlame;
            HitSound = SoundID.Tink;
            AdjTiles = new int[] { TileID.Anvils };
        }
    }
}
