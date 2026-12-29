using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class BossChecklistIntegration : ModSystem
    {
        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
                return;

            var entryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<SovereignSigil>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.BossChecklist.TheHollowSovereign.SpawnInfo")
            };

            object result = bossChecklist.Call(
                "LogBoss",
                Mod,
                nameof(TheHollowSovereign),
                19.1f,
                () => GodsOnlyWorld.DownedHollowSovereign,
                ModContent.NPCType<TheHollowSovereign>(),
                entryData);

            if (!Equals(result, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept The Hollow Sovereign. Response: {result ?? "null"}");

            var redlineEntryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<MarsCoreSigil>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.BossChecklist.RedlineTitan.SpawnInfo")
            };

            object redlineResult = bossChecklist.Call(
                "LogBoss",
                Mod,
                nameof(RedlineTitan),
                20.1f,
                () => GodsOnlyWorld.DownedRedlineTitan,
                ModContent.NPCType<RedlineTitan>(),
                redlineEntryData);

            if (!Equals(redlineResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept Redline Titan. Response: {redlineResult ?? "null"}");
        }
    }
}
