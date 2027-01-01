using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.Tiles
{
    public class AuricTeslaOreTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.Chlorophyte;

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 850;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 1200;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            AddMapEntry(new Color(255, 215, 70), CreateMapEntryName());
            RegisterItemDrop(ModContent.ItemType<AuricTeslaOre>());
            DustType = DustID.GoldFlame;
            HitSound = SoundID.Tink;
            MineResist = 4f;
            MinPick = 225;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => DownedBossSystem.downedYharonBlazingDragon;

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 screenOffset = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            Vector2 position = new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + screenOffset;
            Rectangle frame = new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 16);
            Color tint = Lighting.GetColor(i, j).MultiplyRGBA(new Color(255, 220, 70));
            spriteBatch.Draw(texture, position, frame, tint);
            return false;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.35f;
            g = 0.25f;
            b = 0.08f;
        }
    }
}
