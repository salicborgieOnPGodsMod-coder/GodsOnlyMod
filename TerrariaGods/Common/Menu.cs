using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace GodsOnlyMod.TerrariaGods.Common.Menu
{
    public class HellfireAbyssMenu : ModMenu
    {
        public override string DisplayName => "Terraria Gods: Chaos & Cosmos";

        public override int Music => MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmosSovereignTheme");

        public override Asset<Texture2D> SunTexture => TextureAssets.Sun3;
        public override Asset<Texture2D> MoonTexture => TextureAssets.Moon[2];

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            drawColor = new Color(220, 175, 255);
            logoScale *= 1.03f + (float)global::System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.5f) * 0.015f;

            var font = FontAssets.DeathText.Value;
            Vector2 titleSize = font.MeasureString("GODS");
            Vector2 titlePosition = logoDrawCenter + new Vector2(0f, 65f * logoScale);
#pragma warning disable IDE0058 // Expression value is never used
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, "GODS", titlePosition, new Color(255, 104, 166), new Color(18, 7, 27, 230), 0f, titleSize * 0.5f, new Vector2(0.42f), spread: 1f);
#pragma warning restore IDE0058 // Expression value is never used
            return true;
        }
    }
}
