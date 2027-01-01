using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class ElectricOreTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/ElectricOreTile";

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 740;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 1100;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            AddMapEntry(new Color(40, 170, 255), CreateMapEntryName());
            RegisterItemDrop(ModContent.ItemType<ElectricOre>());
            DustType = DustID.Electric;
            HitSound = SoundID.Tink;
            MineResist = 2f;
            MinPick = 55;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => DownedBossSystem.downedTyrantWarrior;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.08f;
            g = 0.35f;
            b = 0.75f;
        }
    }

    // 2. Electric Bar Placed Tile
    public class ElectricBarTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.MetalBars;

        public override void SetStaticDefaults()
        {
            Main.tileShine[Type] = 1150;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(65, 185, 255), Language.GetText("MapObject.MetalBar"));
        }
    }
}
