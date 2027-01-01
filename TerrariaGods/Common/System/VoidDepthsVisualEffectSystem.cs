using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class VoidDepthsVisualEffectSystem : ModSystem
    {
        internal const string FilterKey = "TerrariaGods:VoidDepths";

        public override void Load()
        {
            if (Main.dedServ)
                return;

            Filters.Scene[FilterKey] = new Filter(
                new ScreenShaderData("FilterMiniTower").UseColor(0.12f, 0.045f, 0.24f).UseOpacity(0.2f),
                (EffectPriority)SceneEffectPriority.Environment);
        }

        public override void Unload()
        {
            if (!Main.dedServ)
                Filters.Scene.Deactivate(FilterKey);
        }
    }

    public class VoidDepthsVisualEffect : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override bool IsSceneEffectActive(Player player) => player.InModBiome<VoidDepthsBiome>();

        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (Main.dedServ)
                return;

            if (isActive)
#pragma warning disable IDE0058 // Expression value is never used
                Filters.Scene.Activate(VoidDepthsVisualEffectSystem.FilterKey, player.Center);
#pragma warning restore IDE0058 // Expression value is never used
            else
                Filters.Scene.Deactivate(VoidDepthsVisualEffectSystem.FilterKey);
        }
    }
}
