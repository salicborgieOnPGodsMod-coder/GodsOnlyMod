using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    // Auric Tesla Bar Placed Tile
    public class AuricTeslaBarTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.MetalBars;

        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1200;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(255, 220, 80), Language.GetText("MapObject.MetalBar"));
        }
    }

    // 3. Electric Temple Brick Tile (Used for the Electric Temple structure)
    public class ElectricTempleBrickTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.LihzahrdBrick;

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            AddMapEntry(new Color(80, 210, 255), CreateMapEntryName());
            DustType = DustID.Electric;
            HitSound = SoundID.Tink;
            MinPick = 180;
        }
    }
}
