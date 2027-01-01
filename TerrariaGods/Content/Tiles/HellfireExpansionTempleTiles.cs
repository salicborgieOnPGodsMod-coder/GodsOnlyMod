using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public abstract class HellfireTempleTile : ModTile
    {
        protected abstract string AssetName { get; }
        protected abstract int DropItemType { get; }
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/HellfireExpansion/" + AssetName;

        protected void SetSolidDefaults(Color mapColor, int dustType)
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = dustType;
            HitSound = SoundID.Tink;
            MinPick = 65;
            AddMapEntry(mapColor, CreateMapEntryName());
            RegisterItemDrop(DropItemType);
        }
    }

    public class HellfireTempleBrickTile : HellfireTempleTile
    {
        protected override string AssetName => "HellfireTempleBrickTile";
        protected override int DropItemType => ModContent.ItemType<HellfireTempleBrickItem>();
        public override void SetStaticDefaults() => SetSolidDefaults(new Color(119, 52, 65), DustID.Shadowflame);
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem) =>
            fail = !Main.hardMode;
    }

    public class HellfireTemplePlatformTile : HellfireTempleTile
    {
        protected override string AssetName => "HellfireTemplePlatformTile";
        protected override int DropItemType => ModContent.ItemType<HellfireTemplePlatformItem>();
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);
            DustType = DustID.Shadowflame;
            HitSound = SoundID.Tink;
            MinPick = 65;
            AddMapEntry(new Color(170, 88, 98), CreateMapEntryName());
            RegisterItemDrop(DropItemType);
        }
    }

    public class HellfireTempleCrystalTile : HellfireTempleTile
    {
        protected override string AssetName => "HellfireTempleCrystalTile";
        protected override int DropItemType => ModContent.ItemType<HellfireTempleCrystalItem>();
        public override void SetStaticDefaults()
        {
            SetSolidDefaults(new Color(153, 104, 226), DustID.PurpleCrystalShard);
            Main.tileShine[Type] = 750;
            Main.tileLighted[Type] = true;
            MineResist = 1.5f;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.28f;
            g = 0.12f;
            b = 0.52f;
        }
    }

    public class HellfireTemplePillarTile : HellfireTempleTile
    {
        protected override string AssetName => "HellfireTemplePillarTile";
        protected override int DropItemType => ModContent.ItemType<HellfireTemplePillarItem>();
        public override void SetStaticDefaults() => SetSolidDefaults(new Color(67, 75, 116), DustID.PurpleCrystalShard);
    }
}
