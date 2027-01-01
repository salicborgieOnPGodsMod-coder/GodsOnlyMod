using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class AetherglassBlockTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/HellfireExpansion/HellfireTempleCrystalTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            DustType = DustID.PurpleCrystalShard;
            HitSound = SoundID.Tink;
            MineResist = 2f;
            MinPick = 65;
            AddMapEntry(new Color(115, 91, 190), CreateMapEntryName());
            RegisterItemDrop(ModContent.ItemType<AetherglassBlockItem>());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.16f;
            g = 0.08f;
            b = 0.3f;
        }
    }

    public class AetherglassWall : ModWall
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Walls/VoidDepthsWall";

        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustID.PurpleCrystalShard;
            AddMapEntry(new Color(73, 56, 125), CreateMapEntryName());
            RegisterItemDrop(ModContent.ItemType<AetherglassWallItem>());
        }
    }
}
