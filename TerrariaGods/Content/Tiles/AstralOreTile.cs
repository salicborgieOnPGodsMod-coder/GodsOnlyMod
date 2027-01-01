using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class AstralOreTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/AstralOreTile";

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 790;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 950;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            MineResist = 3f;
            MinPick = 200;
            DustType = DustID.PurpleCrystalShard;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<AstralOre>());
            AddMapEntry(new Color(128, 86, 231), CreateMapEntryName());
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => DownedBossSystem.downedAstralDeus;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.25f;
            g = 0.12f;
            b = 0.55f;
        }
    }
}
