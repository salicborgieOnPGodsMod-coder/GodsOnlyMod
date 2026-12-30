using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;

namespace GodsOnlyMod.Core
{
    public abstract class OceanSurfaceBackgroundStyle : ModSurfaceBackgroundStyle
    {
        protected abstract string Region { get; }

        public override int ChooseFarTexture() => BackgroundTextureLoader.GetBackgroundSlot($"GodsOnlyMod/Backgrounds/{Region}Far");
        public override int ChooseMiddleTexture() => BackgroundTextureLoader.GetBackgroundSlot($"GodsOnlyMod/Backgrounds/{Region}Middle");

        public override int ChooseCloseTexture(ref float scale, ref double parallax, ref float a, ref float b)
        {
            scale = 1f;
            parallax = 0.15;
            return BackgroundTextureLoader.GetBackgroundSlot($"GodsOnlyMod/Backgrounds/{Region}Close");
        }

        public override void ModifyFarFades(float[] fades, float transitionSpeed)
        {
            for (int i = 0; i < fades.Length; i++)
                fades[i] = MathHelper.Clamp(fades[i] + (i == Slot ? transitionSpeed : -transitionSpeed), 0f, 1f);
        }
    }

    public class OceanBelowSurfaceBackgroundStyle : OceanSurfaceBackgroundStyle
    {
        protected override string Region => "OceanBelow";
    }

    public class MarianaSurfaceBackgroundStyle : OceanSurfaceBackgroundStyle
    {
        protected override string Region => "Mariana";
    }

    public class VoidDepthsSurfaceBackgroundStyle : OceanSurfaceBackgroundStyle
    {
        protected override string Region => "VoidDepths";
    }

    public abstract class OceanUndergroundBackgroundStyle : ModUndergroundBackgroundStyle
    {
        protected abstract string Region { get; }

        public override void FillTextureArray(int[] textureSlots)
        {
            for (int i = 0; i < 4; i++)
                textureSlots[i] = BackgroundTextureLoader.GetBackgroundSlot($"GodsOnlyMod/Backgrounds/{Region}Layer{i}");
        }
    }

    public class OceanBelowUndergroundBackgroundStyle : OceanUndergroundBackgroundStyle
    {
        protected override string Region => "OceanBelow";
    }

    public class MarianaUndergroundBackgroundStyle : OceanUndergroundBackgroundStyle
    {
        protected override string Region => "Mariana";
    }

    public class VoidDepthsUndergroundBackgroundStyle : OceanUndergroundBackgroundStyle
    {
        protected override string Region => "VoidDepths";
    }

    public class OceanBelowBiome : ModBiome
    {
        public override int Music => MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/VoidforgedTriarchy");
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeLow;
        public override string BackgroundPath => "GodsOnlyMod/Backgrounds/OceanBelowBestiary";
        public override string MapBackground => "GodsOnlyMod/Backgrounds/OceanBelowMap";
        public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<OceanBelowSurfaceBackgroundStyle>();
        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => ModContent.GetInstance<OceanBelowUndergroundBackgroundStyle>();
        public override bool IsBiomeActive(Player player) => player.GetModPlayer<VoidBiomePlayer>().OceanBelowActive;
    }

    public class MarianaTrenchBiome : ModBiome
    {
        public override int Music => MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/VoidforgedTriarchy");
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeLow;
        public override string BackgroundPath => "GodsOnlyMod/Backgrounds/MarianaBestiary";
        public override string MapBackground => "GodsOnlyMod/Backgrounds/MarianaMap";
        public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<MarianaSurfaceBackgroundStyle>();
        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => ModContent.GetInstance<MarianaUndergroundBackgroundStyle>();
        public override bool IsBiomeActive(Player player) => player.GetModPlayer<VoidBiomePlayer>().MarianaTrenchActive;
    }

    public class VoidDepthsBiome : ModBiome
    {
        public override int Music => MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/EndlessGod");
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override string BackgroundPath => "GodsOnlyMod/Backgrounds/VoidDepthsBestiary";
        public override string MapBackground => "GodsOnlyMod/Backgrounds/VoidDepthsMap";
        public override bool MapBackgroundFullbright => true;
        public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<VoidDepthsSurfaceBackgroundStyle>();
        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => ModContent.GetInstance<VoidDepthsUndergroundBackgroundStyle>();
        public override bool IsBiomeActive(Player player) => player.GetModPlayer<VoidBiomePlayer>().UndergroundVoidActive;
        public override void MapBackgroundColor(ref Color color) => color = new Color(28, 12, 52);
    }
}
