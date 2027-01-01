using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class MarianaTrenchStoneTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/MarianaTrenchStoneTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.BlueCrystalShard;
            MineResist = 2f;
            RegisterItemDrop(ModContent.ItemType<MarianaTrenchStoneBlockItem>());
            AddMapEntry(new Color(29, 83, 126), CreateMapEntryName());
        }
    }

    public class VoidDepthStoneTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/VoidDepthStoneTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.PurpleCrystalShard;
            MineResist = 2.5f;
            RegisterItemDrop(ModContent.ItemType<VoidDepthStoneBlockItem>());
            AddMapEntry(new Color(55, 34, 94), CreateMapEntryName());
        }
    }

    public class VoidOreTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/VoidOreTile";

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 850;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 900;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            MineResist = 5f;
            MinPick = 225;
            DustType = DustID.PurpleCrystalShard;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<VoidOre>());
            AddMapEntry(new Color(121, 75, 196), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.19f;
            g = 0.08f;
            b = 0.42f;
        }
    }

    public class MarianaTrenchWall : ModWall
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Walls/MarianaTrenchWall";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustID.BlueCrystalShard;
            AddMapEntry(new Color(18, 52, 83));
        }
    }

    public class VoidDepthsWall : ModWall
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Walls/VoidDepthsWall";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustID.PurpleCrystalShard;
            AddMapEntry(new Color(36, 22, 63));
        }
    }
}
