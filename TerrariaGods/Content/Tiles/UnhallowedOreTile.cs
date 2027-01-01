using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class UnhallowedOreTile : ModTile
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/Tiles/UnhallowedOreTile";

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 790;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 800;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            MineResist = 3f;
            MinPick = 200;
            DustType = DustID.Shadowflame;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<UnhallowedOre>());
            AddMapEntry(new Color(104, 53, 133), CreateMapEntryName());
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => NPC.downedPlantBoss;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.13f;
            g = 0.035f;
            b = 0.22f;
        }
    }
}
