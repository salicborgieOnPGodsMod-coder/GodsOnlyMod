using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Content.Tiles
{
    public class UnhallowedOreTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 720;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 700;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            MineResist = 2f;
            MinPick = 100;
            DustType = DustID.Corruption;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<UnhallowedOre>());
            AddMapEntry(new Color(91, 48, 123), CreateMapEntryName());
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => NPC.downedPlantBoss;
    }

    public class HallowedOreTile : ModTile
    {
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
            DustType = DustID.GoldFlame;
            HitSound = SoundID.Tink;
            RegisterItemDrop(ModContent.ItemType<HallowedOre>());
            AddMapEntry(new Color(255, 242, 174), CreateMapEntryName());
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => NPC.downedPlantBoss;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.30f;
            g = 0.27f;
            b = 0.12f;
        }
    }
}
