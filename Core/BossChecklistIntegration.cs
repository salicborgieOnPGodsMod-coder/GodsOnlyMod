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

            var wormEntryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<VoidSnailLure>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.BossChecklist.VoidWormHead.SpawnInfo")
            };

            object wormResult = bossChecklist.Call(
                "LogBoss",
                Mod,
                nameof(VoidWormHead),
                21.1f,
                () => GodsOnlyWorld.DownedStarforgedWorm,
                ModContent.NPCType<VoidWormHead>(),
                wormEntryData);

            if (!Equals(wormResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the Void Worm. Response: {wormResult ?? "null"}");

            var triarchyEntryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<VoidforgedSigil>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.BossChecklist.VoidforgedTriarchy.SpawnInfo")
            };

            object triarchyResult = bossChecklist.Call(
                "LogBoss",
                Mod,
                "VoidforgedTriarchy",
                22.1f,
                () => VoidforgedTriarchySystem.DownedTriarchy,
                ModContent.NPCType<VoidforgedAxiom>(),
                triarchyEntryData);

            if (!Equals(triarchyResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the Voidforged Triarchy. Response: {triarchyResult ?? "null"}");

            var aetherfallEntryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<AetherfallBeacon>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.BossChecklist.Aetherfall.SpawnInfo")
            };
            var aetherfallNpcTypes = new List<int>
            {
                ModContent.NPCType<AetherfallScout>(),
                ModContent.NPCType<AetherfallSentinel>(),
                ModContent.NPCType<AetherfallSovereign>()
            };

            object eventResult = bossChecklist.Call(
                "LogEvent",
                Mod,
                "Aetherfall",
                23f,
                () => AetherfallEventSystem.DownedAetherfall,
                aetherfallNpcTypes,
                aetherfallEntryData);
            if (!Equals(eventResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the Aetherfall event. Response: {eventResult ?? "null"}");

            object sentinelResult = bossChecklist.Call(
                "LogMiniBoss",
                Mod,
                nameof(AetherfallSentinel),
                23.01f,
                () => AetherfallEventSystem.DownedSentinel,
                ModContent.NPCType<AetherfallSentinel>(),
                aetherfallEntryData);
            if (!Equals(sentinelResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the Aetherfall Sentinel. Response: {sentinelResult ?? "null"}");

            object sovereignResult = bossChecklist.Call(
                "LogBoss",
                Mod,
                nameof(AetherfallSovereign),
                23.02f,
                () => AetherfallEventSystem.DownedAetherfall,
                ModContent.NPCType<AetherfallSovereign>(),
                aetherfallEntryData);
            if (!Equals(sovereignResult, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the Aetherfall Sovereign. Response: {sovereignResult ?? "null"}");
        }
    }
}
