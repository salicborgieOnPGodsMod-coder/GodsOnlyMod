using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace GodsOnlyMod.Core
{
    public enum GodsOnlyDifficulty
    {
        Explorer,
        Godslayer,
        Deity
    }

    public class GodsOnlyConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(GodsOnlyDifficulty.Godslayer)]
        public GodsOnlyDifficulty Difficulty { get; set; }

        [DefaultValue(true)]
        public bool RecolorVanillaBosses { get; set; }

        [DefaultValue(true)]
        public bool EnlargeVanillaBosses { get; set; }

        [DefaultValue(1.35f)]
        [Terraria.ModLoader.Config.Range(1f, 3f)]
        public float VanillaBossStatMultiplier { get; set; }

        [DefaultValue(true)]
        public bool ReworkVanillaEnemies { get; set; }

        [DefaultValue(true)]
        public bool RecolorVanillaEnemies { get; set; }

        [DefaultValue(true)]
        public bool EnlargeVanillaEnemies { get; set; }

        [DefaultValue(1.15f)]
        [Terraria.ModLoader.Config.Range(0.5f, 3f)]
        public float VanillaEnemyStatMultiplier { get; set; }

        [DefaultValue(1.15f)]
        [Terraria.ModLoader.Config.Range(0.5f, 3f)]
        public float VanillaWeaponDamageMultiplier { get; set; }

        [DefaultValue(1.15f)]
        [Terraria.ModLoader.Config.Range(0.5f, 3f)]
        public float VanillaArmorDefenseMultiplier { get; set; }

        [DefaultValue("")]
        public string ModdedStarterItems { get; set; }

        public float DifficultyMultiplier => Difficulty switch
        {
            GodsOnlyDifficulty.Explorer => 0.7f,
            GodsOnlyDifficulty.Deity => 1.4f,
            _ => 1f
        };
    }

    public class GodsOnlyWorldGenConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(false)]
        public bool LegendaryMode { get; set; }
    }
}
