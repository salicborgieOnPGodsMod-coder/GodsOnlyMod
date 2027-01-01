using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class DreadnoughtLabBlock : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/DreadnoughtLabBlock";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;
            DustType = DustID.Electric;
            HitSound = SoundID.Tink;
            MineResist = 3f;
            MinPick = 100;
            AddMapEntry(new Color(55, 74, 91), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.035f;
            g = 0.11f;
            b = 0.16f;
        }
    }

    public class DreadnoughtLabWall : ModWall
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/DreadnoughtLabWall";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustID.Electric;
            AddMapEntry(new Color(25, 38, 53));
        }
    }
}
