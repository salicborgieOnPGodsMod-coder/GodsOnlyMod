using System;
using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Items.Consumables;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.CosmicMechs;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ThunderWeaver;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class BossChecklistIntegrationSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
                return;

            RegisterBoss(bossChecklist, nameof(CosmosSlime), 1.5f, ModContent.NPCType<CosmosSlime>(), () => DownedBossSystem.downedCosmosSlime, ModContent.ItemType<CosmosSlimeSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfSeer), 1.6f, ModContent.NPCType<HarbingerOfSeer>(), () => DownedBossSystem.downedHarbingerOfSeer, ModContent.ItemType<HarbingerOfSeerSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfSoul), 1.61f, ModContent.NPCType<HarbingerOfSoul>(), () => DownedBossSystem.downedHarbingerOfSoul, ModContent.ItemType<HarbingerOfSoulSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfSpirit), 1.62f, ModContent.NPCType<HarbingerOfSpirit>(), () => DownedBossSystem.downedHarbingerOfSpirit, ModContent.ItemType<HarbingerOfSpiritSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfDecay), 1.63f, ModContent.NPCType<HarbingerOfDecay>(), () => DownedBossSystem.downedHarbingerOfDecay, ModContent.ItemType<HarbingerOfDecaySigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfDeath), 1.64f, ModContent.NPCType<HarbingerOfDeath>(), () => DownedBossSystem.downedHarbingerOfDeath, ModContent.ItemType<HarbingerOfDeathSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfLies), 1.65f, ModContent.NPCType<HarbingerOfLies>(), () => DownedBossSystem.downedHarbingerOfLies, ModContent.ItemType<HarbingerOfLiesSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfTruth), 1.66f, ModContent.NPCType<HarbingerOfTruth>(), () => DownedBossSystem.downedHarbingerOfTruth, ModContent.ItemType<HarbingerOfTruthSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfCosmos), 1.67f, ModContent.NPCType<HarbingerOfCosmos>(), () => DownedBossSystem.downedHarbingerOfCosmos, ModContent.ItemType<HarbingerOfCosmosSigil>());
            RegisterBoss(bossChecklist, nameof(HarbingerOfLife), 1.68f, ModContent.NPCType<HarbingerOfLife>(), () => DownedBossSystem.downedHarbingerOfLife, ModContent.ItemType<HarbingerOfLifeSigil>());
            RegisterBoss(bossChecklist, nameof(DesertSerpent), 3.4f, ModContent.NPCType<DesertSerpent>(), () => DownedBossSystem.downedDesertSerpent, ModContent.ItemType<DesertSerpentSigil>());
            RegisterBoss(bossChecklist, nameof(DesertMeg), 3.5f, ModContent.NPCType<DesertMeg>(), () => DownedBossSystem.downedDesertMeg, ModContent.ItemType<DesertMegSigil>());
            RegisterBoss(bossChecklist, nameof(TyrantWarrior), 3.6f, ModContent.NPCType<TyrantWarrior>(), () => DownedBossSystem.downedTyrantWarrior, ModContent.ItemType<TyrantWarriorSigil>());
            RegisterBoss(bossChecklist, nameof(CosmicGeneral), 3.7f, ModContent.NPCType<CosmicGeneral>(), () => DownedBossSystem.downedCosmicGeneral, ModContent.ItemType<CosmicGeneralSigil>());
            RegisterBoss(bossChecklist, nameof(CrimsonicPerforators), 5.5f, ModContent.NPCType<CrimsonicPerforators>(), () => DownedBossSystem.downedCrimsonicPerforators, ModContent.ItemType<CrimsonicPerforatorsSigil>());
            RegisterBoss(bossChecklist, nameof(HellfireWarden), 5.6f, ModContent.NPCType<HellfireWarden>(), () => DownedBossSystem.downedHellfireWarden, ModContent.ItemType<CinderIdol>());
            RegisterBoss(bossChecklist, nameof(CorruptedHive), 5.9f, ModContent.NPCType<CorruptedHive>(), () => DownedBossSystem.downedCorruptedHive, ModContent.ItemType<CorruptedHiveSigil>());
            RegisterBoss(bossChecklist, nameof(ThunderWeaver), 7.1f, new List<int> { ModContent.NPCType<ThunderWeaver>(), ModContent.NPCType<ThunderWeaverBody>(), ModContent.NPCType<ThunderWeaverTail>() }, () => DownedBossSystem.downedThunderWeaver, ModContent.ItemType<ThunderousCore>());
            RegisterBoss(bossChecklist, nameof(ElectricWeaver), 7.2f, new List<int> { ModContent.NPCType<ElectricWeaver>(), ModContent.NPCType<ElectricWeaverBody>(), ModContent.NPCType<ElectricWeaverTail>() }, () => DownedBossSystem.downedElectricWeaver, ModContent.ItemType<ElectricArchWorm>());
            RegisterBoss(bossChecklist, nameof(CosmosHarbinger), 14.1f, ModContent.NPCType<CosmosHarbinger>(), () => DownedBossSystem.downedCosmosHarbinger, ModContent.ItemType<CosmicAbyssalCrown>());
            RegisterBoss(bossChecklist, nameof(DevourerOfCosmosHead), 14.2f, new List<int> { ModContent.NPCType<DevourerOfCosmosHead>(), ModContent.NPCType<DevourerOfCosmosBody>(), ModContent.NPCType<DevourerOfCosmosTail>() }, () => DownedBossSystem.downedDevourerOfCosmos, ModContent.ItemType<CosmicVoidCore>());
            RegisterBoss(bossChecklist, nameof(Yharon), 14.3f, ModContent.NPCType<Yharon>(), () => DownedBossSystem.downedYharonBlazingDragon, ModContent.ItemType<BlazingDragonEgg>());
            RegisterBoss(bossChecklist, nameof(Yaron), 14.35f, ModContent.NPCType<Yaron>(), () => DownedBossSystem.downedYaron, ModContent.ItemType<BabyDragonWhistle>());
            RegisterBoss(bossChecklist, nameof(CosmicAres), 14.4f, ModContent.NPCType<CosmicAres>(), () => DownedBossSystem.downedCosmicAres, ModContent.ItemType<CosmicExoPrism>());
            RegisterBoss(bossChecklist, nameof(CosmicArtemis), 14.41f, ModContent.NPCType<CosmicArtemis>(), () => DownedBossSystem.downedCosmicArtemis, ModContent.ItemType<CosmicArtemisSigil>());
            RegisterBoss(bossChecklist, nameof(CosmicApollo), 14.42f, ModContent.NPCType<CosmicApollo>(), () => DownedBossSystem.downedCosmicApollo, ModContent.ItemType<CosmicApolloSigil>());
            RegisterBoss(bossChecklist, nameof(SupremeGoddessCalamitas), 14.5f, ModContent.NPCType<SupremeGoddessCalamitas>(), () => DownedBossSystem.downedBrimstoneGoddessCalamitas, ModContent.ItemType<BrimstoneGoddessChalice>());
            RegisterBoss(bossChecklist, nameof(AstralDeus), 14.6f, ModContent.NPCType<AstralDeus>(), () => DownedBossSystem.downedAstralDeus, ModContent.ItemType<AstralDeusSigil>());
            RegisterBoss(bossChecklist, nameof(BrimstoneHerald), 18.04f, ModContent.NPCType<BrimstoneHerald>(), () => DownedBossSystem.downedBrimstoneHerald, ModContent.ItemType<BrimstoneHeraldSigil>());
            RegisterBoss(bossChecklist, nameof(TrueMeleePillar), 18.05f, new List<int> { ModContent.NPCType<TrueMeleePillar>(), ModContent.NPCType<CelestiaPillar>() }, () => DownedBossSystem.downedTrueMeleePillar && DownedBossSystem.downedCelestiaPillar, ModContent.ItemType<PillarStarterBag>());
            RegisterBoss(bossChecklist, nameof(CosmicPillar), 18.06f, ModContent.NPCType<CosmicPillar>(), () => DownedBossSystem.downedCosmicPillar, ModContent.ItemType<PillarStarterBag>());
            RegisterBoss(bossChecklist, nameof(SymphoniaPillar), 18.07f, ModContent.NPCType<SymphoniaPillar>(), () => DownedBossSystem.downedSymphoniaPillar, ModContent.ItemType<PillarStarterBag>());
            RegisterBoss(bossChecklist, nameof(RadiantPillar), 18.08f, ModContent.NPCType<RadiantPillar>(), () => DownedBossSystem.downedRadiantPillar, ModContent.ItemType<PillarStarterBag>());
            RegisterBoss(bossChecklist, nameof(NecromancerPillar), 18.09f, ModContent.NPCType<NecromancerPillar>(), () => DownedBossSystem.downedNecromancerPillar, ModContent.ItemType<PillarStarterBag>());
            RegisterBoss(bossChecklist, nameof(CosmosSovereign), 18.1f, ModContent.NPCType<CosmosSovereign>(), () => DownedBossSystem.downedCosmosSovereign, ModContent.ItemType<CosmosSovereignSigil>());
            RegisterBoss(bossChecklist, nameof(AstralgelionSlime), 18.3f, ModContent.NPCType<AstralgelionSlime>(), () => DownedBossSystem.downedAstralgelionSlime, ModContent.ItemType<AstralgelionSigil>());
            RegisterBoss(bossChecklist, nameof(HeartOfCthulhu), 18.75f, ModContent.NPCType<HeartOfCthulhu>(), () => DownedBossSystem.downedHeartOfCthulhu, ModContent.ItemType<HeartOfCthulhuSigil>());
            RegisterBoss(bossChecklist, nameof(TheTrueVoid), 19.1f, ModContent.NPCType<TheTrueVoid>(), () => DownedBossSystem.downedTrueVoid, ModContent.ItemType<TrueVoidSigil>());
            RegisterBoss(bossChecklist, nameof(CosmicChampion), 20f, ModContent.NPCType<CosmicChampion>(), () => DownedBossSystem.downedCosmicChampion, ModContent.ItemType<CosmicChampionSigil>());
            RegisterBoss(bossChecklist, nameof(TheCosmicVoid), 21f, ModContent.NPCType<TheCosmicVoid>(), () => DownedBossSystem.downedCosmicVoid, ModContent.ItemType<CosmicVoidSigil>());
            RegisterBoss(bossChecklist, nameof(TrueCosmosVoid), 22f, ModContent.NPCType<TrueCosmosVoid>(), () => DownedBossSystem.downedTrueCosmosVoid, ModContent.ItemType<TrueCosmosVoidSigil>());
            RegisterBoss(bossChecklist, nameof(EricPrimordialLeviathan), 22.5f, new List<int> { ModContent.NPCType<EricPrimordialLeviathan>(), ModContent.NPCType<EricPrimordialLeviathanBody>(), ModContent.NPCType<EricPrimordialLeviathanTail>() }, () => DownedBossSystem.downedEricPrimordialLeviathan, ModContent.ItemType<EricPrimordialLeviathanSigil>(), "Mods.GodsOnlyMod.TerrariaGods.BossChecklist.EricPrimordialLeviathan.SpawnInfo");
            RegisterBoss(bossChecklist, nameof(CosmosChampionOfVoid), 23f, ModContent.NPCType<CosmosChampionOfVoid>(), () => DownedBossSystem.downedCosmosChampionOfVoid, ModContent.ItemType<CosmosChampionOfVoidSigil>());
            RegisterBoss(bossChecklist, nameof(UltimateSingularity), 68f, ModContent.NPCType<UltimateSingularity>(), () => DownedBossSystem.downedUltimateSingularity, ModContent.ItemType<UltimateSingularitySigil>());
            RegisterBoss(bossChecklist, nameof(AetherfallSovereign), 23.3f, ModContent.NPCType<AetherfallSovereign>(), () => AetherfallSystem.Completed, ModContent.ItemType<AetherfallSigil>(), "Mods.GodsOnlyMod.TerrariaGods.BossChecklist.AetherfallSovereign.SpawnInfo");
            RegisterAetherfallEntries(bossChecklist);
        }

        private void RegisterAetherfallEntries(Mod bossChecklist)
        {
            var entryData = new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<AetherfallSigil>(),
                ["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.TerrariaGods.BossChecklist.Aetherfall.SpawnInfo")
            };
            RegisterSpecial(bossChecklist, "LogEvent", "Aetherfall", 23.2f, () => AetherfallSystem.Completed, new List<int> { ModContent.NPCType<AetherfallWraith>() }, entryData);
            entryData["spawnInfo"] = Language.GetText("Mods.GodsOnlyMod.TerrariaGods.BossChecklist.AetherfallHarrier.SpawnInfo");
            RegisterSpecial(bossChecklist, "LogMiniBoss", nameof(AetherfallHarrier), 23.25f, () => AetherfallSystem.Completed, ModContent.NPCType<AetherfallHarrier>(), entryData);
        }

        private void RegisterSpecial(Mod bossChecklist, string callName, string internalName, float progression, Func<bool> downed, object npcTypes, Dictionary<string, object> entryData)
        {
            object result = bossChecklist.Call(callName, Mod, internalName, progression, downed, npcTypes, entryData);
            if (!Equals(result, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the '{callName}' entry '{internalName}'. Response: {result ?? "null"}");
        }
        private void RegisterBoss(Mod bossChecklist, string internalName, float progression, object npcTypes, Func<bool> downed, int summonItem, string spawnInfoKey = null)
        {
            var entryData = new Dictionary<string, object>
            {
                ["spawnItems"] = summonItem,
                ["spawnInfo"] = Language.GetText(spawnInfoKey ?? "Mods.GodsOnlyMod.TerrariaGods.BossChecklist.GenericSpawnInfo")
            };

            object result = bossChecklist.Call("LogBoss", Mod, internalName, progression, downed, npcTypes, entryData);
            if (!Equals(result, "Success"))
                Mod.Logger.Warn($"Boss Checklist did not accept the entry '{internalName}'. Response: {result ?? "null"}");
        }
    }
}



