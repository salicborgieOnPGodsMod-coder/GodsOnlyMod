using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Content.Tiles
{
    public class SkyholdStoneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.Stone;
            AddMapEntry(new Color(60, 67, 109), CreateMapEntryName());
        }
    }

    public class AetheriumOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.BlueCrystalShard;
            MineResist = 4f;
            MinPick = 210;
            AddMapEntry(new Color(70, 226, 226), CreateMapEntryName());
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<AetheriumOre>());
        }
    }

    public class SkyLuminiteDepositTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.LunarOre;
            MineResist = 5f;
            MinPick = 225;
            AddMapEntry(new Color(191, 132, 255), CreateMapEntryName());
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ItemID.LunarBar);
        }
    }

    public class SkyholdBeaconTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            AddMapEntry(new Color(90, 245, 255), CreateMapEntryName());
            DustType = DustID.BlueTorch;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            return false;
        }
    }
}
