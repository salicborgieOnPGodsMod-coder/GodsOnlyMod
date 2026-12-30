using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Content.Tiles
{
    public class AetherfallPrismTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/Content/Tiles/AetheriumOreTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.BlueTorch;
            MineResist = 2f;
            MinPick = 65;
            AddMapEntry(new Color(78, 201, 230), CreateMapEntryName());
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<AetherfallBlockItem>());
        }
    }

    public class AetherfallPrismWall : ModWall
    {
        public override string Texture => "Terraria/Images/Wall_1";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustID.BlueTorch;
            AddMapEntry(new Color(45, 99, 132), CreateMapEntryName());
        }

        public override void KillWall(int i, int j, ref bool fail)
        {
            if (!fail && Main.rand.NextBool(3))
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<AetherfallWallItem>());
        }
    }
}
