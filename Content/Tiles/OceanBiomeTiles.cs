using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Content.Tiles
{
    public class OceanStoneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.BlueTorch;
            MineResist = 1.5f;
            MinPick = 100;
            RegisterItemDrop(ModContent.ItemType<OceanStoneItem>());
            AddMapEntry(new Color(26, 73, 125), CreateMapEntryName());
        }
    }

    public class MarianaStoneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.Stone;
            MineResist = 3f;
            MinPick = 150;
            RegisterItemDrop(ModContent.ItemType<MarianaStoneItem>());
            AddMapEntry(new Color(19, 34, 68), CreateMapEntryName());
        }
    }

    public class AncientRuinTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.Stone;
            MineResist = 4f;
            MinPick = 180;
            RegisterItemDrop(ModContent.ItemType<AncientRuinBrickItem>());
            AddMapEntry(new Color(35, 44, 71), CreateMapEntryName());
        }
    }

    public class VoidstoneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileLighted[Type] = true;
            DustType = DustID.Shadowflame;
            MineResist = 5f;
            MinPick = 210;
            RegisterItemDrop(ModContent.ItemType<VoidstoneItem>());
            AddMapEntry(new Color(15, 9, 32), CreateMapEntryName());
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => NPC.downedMoonlord;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.035f;
            g = 0.005f;
            b = 0.11f;
        }
    }

    public class VoidDirtTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.Shadowflame;
            RegisterItemDrop(ModContent.ItemType<VoidDirtItem>());
            AddMapEntry(new Color(23, 12, 39), CreateMapEntryName());
        }
    }

    public class VoidGrassTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileLighted[Type] = true;
            DustType = DustID.Shadowflame;
            RegisterItemDrop(ModContent.ItemType<VoidGrassItem>());
            AddMapEntry(new Color(46, 16, 71), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.07f;
            g = 0.015f;
            b = 0.16f;
        }
    }

    public class GlowingCoralTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileLighted[Type] = true;
            DustType = DustID.BlueTorch;
            RegisterItemDrop(ModContent.ItemType<GlowingCoralItem>());
            AddMapEntry(new Color(32, 164, 213), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.02f;
            g = 0.16f;
            b = 0.28f;
        }
    }

    public class VoidCrystalTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileLighted[Type] = true;
            DustType = DustID.Shadowflame;
            RegisterItemDrop(ModContent.ItemType<VoidCrystalItem>());
            AddMapEntry(new Color(122, 42, 225), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.16f;
            g = 0.025f;
            b = 0.32f;
        }
    }

    public class VoidGlowTreeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLighted[Type] = true;
            DustType = DustID.Shadowflame;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.addTile(Type);
            RegisterItemDrop(ModContent.ItemType<VoidGlowTreeItem>());
            AddMapEntry(new Color(77, 31, 134), CreateMapEntryName());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.10f;
            g = 0.015f;
            b = 0.25f;
        }
    }
}
