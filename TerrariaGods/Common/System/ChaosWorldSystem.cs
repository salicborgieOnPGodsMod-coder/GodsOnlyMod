using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Configs;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class ChaosWorldSystem : ModSystem
    {
        private bool? lastAnnouncedChaosState;

        public override void OnWorldLoad()
        {
            lastAnnouncedChaosState = null;
        }

        public override void PostUpdatePlayers()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            TerrariaGodsConfig config = TerrariaGodsConfig.Instance;
            bool chaosEnabled = config.ChaosDifficulty || config.LegendaryDifficulty;
            if (lastAnnouncedChaosState == chaosEnabled)
                return;

            lastAnnouncedChaosState = chaosEnabled;
            if (!config.ChaosChatAnnouncement)
                return;

            string msg = chaosEnabled
                ? $"[Terraria Gods] Chaos Difficulty is ACTIVE in this world. Bosses have {config.ChaosBossHealthMultiplier}x HP and enhanced enrage attacks."
                : "[Terraria Gods] Chaos Difficulty is inactive in this world.";

            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(msg, chaosEnabled ? new Color(255, 70, 130) : Color.LightGray);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(msg), chaosEnabled ? new Color(255, 70, 130) : Color.LightGray);
        }
    }
}
