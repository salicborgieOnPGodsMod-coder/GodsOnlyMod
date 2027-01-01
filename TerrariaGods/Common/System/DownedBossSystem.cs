using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class DownedBossSystem : ModSystem
    {
        public static bool downedHellfireWarden = false;
        public static bool downedThunderWeaver = false;
        public static bool downedElectricWeaver = false;
        public static bool downedCosmosHarbinger = false;
        public static bool downedDevourerOfCosmos = false;
        public static bool downedYharonBlazingDragon = false;
        public static bool downedCosmicAres = false;
        public static bool downedCosmicArtemis = false;
        public static bool downedCosmicApollo = false;
        public static bool downedCosmicMechs = false;
        public static bool downedBrimstoneGoddessCalamitas = false;
        public static bool downedAstralDeus = false;
        public static bool downedCosmosSlime = false;
        public static bool downedHarbingerOfSeer = false;
        public static bool downedHarbingerOfSoul = false;
        public static bool downedHarbingerOfSpirit = false;
        public static bool downedHarbingerOfDecay = false;
        public static bool downedHarbingerOfDeath = false;
        public static bool downedHarbingerOfLies = false;
        public static bool downedHarbingerOfTruth = false;
        public static bool downedHarbingerOfCosmos = false;
        public static bool downedHarbingerOfLife = false;
        public static bool downedBrimstoneHerald = false;
        public static bool downedTrueMeleePillar = false;
        public static bool downedCelestiaPillar = false;
        public static bool downedCosmicPillar = false;
        public static bool downedSymphoniaPillar = false;
        public static bool downedRadiantPillar = false;
        public static bool downedNecromancerPillar = false;
        public static bool downedHeartOfCthulhu = false;
        public static bool downedCosmosSovereign = false;

        public static bool AllHeraldPillarsDefeated => downedTrueMeleePillar
            && downedCelestiaPillar
            && downedCosmicPillar
            && downedSymphoniaPillar
            && downedRadiantPillar
            && downedNecromancerPillar;

        public static void MarkHeraldPillarDefeated(int pillarStyle)
        {
            switch (pillarStyle)
            {
                case 0: downedTrueMeleePillar = true; break;
                case 1: downedCelestiaPillar = true; break;
                case 2: downedCosmicPillar = true; break;
                case 3: downedSymphoniaPillar = true; break;
                case 4: downedRadiantPillar = true; break;
                case 5: downedNecromancerPillar = true; break;
                default: return;
            }

            if (Main.netMode == Terraria.ID.NetmodeID.Server)
                NetMessage.SendData(Terraria.ID.MessageID.WorldData);
        }

        public static void UpdateCosmicMechProgress()
        {
            downedCosmicMechs = downedCosmicAres && downedCosmicArtemis && downedCosmicApollo;
            if (Main.netMode == Terraria.ID.NetmodeID.Server)
                NetMessage.SendData(Terraria.ID.MessageID.WorldData);
        }

        public static bool downedTrueVoid = false;
        public static bool downedCosmicChampion = false;
        public static bool downedCosmicVoid = false;
        public static bool downedTrueCosmosVoid = false;
        public static bool downedEricPrimordialLeviathan = false;
        public static bool downedCosmosChampionOfVoid = false;
        public static bool downedUltimateSingularity = false;
        public static bool downedCrimsonicPerforators = false;
        public static bool downedCorruptedHive = false;
        public static bool downedAstralgelionSlime = false;
        public static bool downedDesertSerpent = false;
        public static bool downedDesertMeg = false;
        public static bool downedTyrantWarrior = false;
        public static bool downedCosmicGeneral = false;

        public static bool downedYaron { get; internal set; }

        public override void ClearWorld()
        {
            downedHellfireWarden = downedThunderWeaver = downedElectricWeaver = downedCosmosHarbinger = false;
            downedDevourerOfCosmos = downedYharonBlazingDragon = false;
            downedCosmicAres = downedCosmicArtemis = downedCosmicApollo = downedCosmicMechs = false;
            downedBrimstoneGoddessCalamitas = false;
            downedAstralDeus = downedCosmosSlime = downedHarbingerOfSeer = downedHarbingerOfSoul = false;
            downedHarbingerOfSpirit = downedHarbingerOfDecay = downedHarbingerOfDeath = downedHarbingerOfLies = false;
            downedHarbingerOfTruth = downedHarbingerOfCosmos = downedHarbingerOfLife = false;
            downedBrimstoneHerald = false;
            downedTrueMeleePillar = downedCelestiaPillar = downedCosmicPillar = false;
            downedSymphoniaPillar = downedRadiantPillar = downedNecromancerPillar = false;
            downedHeartOfCthulhu = downedCosmosSovereign = false;
            downedTrueVoid = downedCosmicChampion = downedCosmicVoid = false;
            downedTrueCosmosVoid = downedEricPrimordialLeviathan = downedCosmosChampionOfVoid = false;
            downedUltimateSingularity = false;
            downedYaron = false;
            downedCrimsonicPerforators = downedCorruptedHive = downedAstralgelionSlime = false;
            downedDesertSerpent = downedDesertMeg = downedTyrantWarrior = downedCosmicGeneral = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedHellfireWarden) tag["downedHellfireWarden"] = true;
            if (downedThunderWeaver) tag["downedThunderWeaver"] = true;
            if (downedElectricWeaver) tag["downedElectricWeaver"] = true;
            if (downedCosmosHarbinger) tag["downedCosmosHarbinger"] = true;
            if (downedDevourerOfCosmos) tag["downedDevourerOfCosmos"] = true;
            if (downedYharonBlazingDragon) tag["downedYharonBlazingDragon"] = true;
            if (downedCosmicAres) tag["downedCosmicAres"] = true;
            if (downedCosmicArtemis) tag["downedCosmicArtemis"] = true;
            if (downedCosmicApollo) tag["downedCosmicApollo"] = true;
            if (downedCosmicMechs) tag["downedCosmicMechs"] = true;
            if (downedBrimstoneGoddessCalamitas) tag["downedBrimstoneGoddessCalamitas"] = true;
            if (downedAstralDeus) tag["downedAstralDeus"] = true;
            if (downedCosmosSlime) tag["downedCosmosSlime"] = true;
            if (downedHarbingerOfSeer) tag["downedHarbingerOfSeer"] = true;
            if (downedHarbingerOfSoul) tag["downedHarbingerOfSoul"] = true;
            if (downedHarbingerOfSpirit) tag["downedHarbingerOfSpirit"] = true;
            if (downedHarbingerOfDecay) tag["downedHarbingerOfDecay"] = true;
            if (downedHarbingerOfDeath) tag["downedHarbingerOfDeath"] = true;
            if (downedHarbingerOfLies) tag["downedHarbingerOfLies"] = true;
            if (downedHarbingerOfTruth) tag["downedHarbingerOfTruth"] = true;
            if (downedHarbingerOfCosmos) tag["downedHarbingerOfCosmos"] = true;
            if (downedHarbingerOfLife) tag["downedHarbingerOfLife"] = true;
            if (downedBrimstoneHerald) tag["downedBrimstoneHerald"] = true;
            if (downedTrueMeleePillar) tag["downedTrueMeleePillar"] = true;
            if (downedCelestiaPillar) tag["downedCelestiaPillar"] = true;
            if (downedCosmicPillar) tag["downedCosmicPillar"] = true;
            if (downedSymphoniaPillar) tag["downedSymphoniaPillar"] = true;
            if (downedRadiantPillar) tag["downedRadiantPillar"] = true;
            if (downedNecromancerPillar) tag["downedNecromancerPillar"] = true;
            if (downedHeartOfCthulhu) tag["downedHeartOfCthulhu"] = true;
            if (downedCosmosSovereign) tag["downedCosmosSovereign"] = true;
            if (downedTrueVoid) tag["downedTrueVoid"] = true;
            if (downedCosmicChampion) tag["downedCosmicChampion"] = true;
            if (downedCosmicVoid) tag["downedCosmicVoid"] = true;
            if (downedTrueCosmosVoid) tag["downedTrueCosmosVoid"] = true;
            if (downedEricPrimordialLeviathan) tag["downedEricPrimordialLeviathan"] = true;
            if (downedCosmosChampionOfVoid) tag["downedCosmosChampionOfVoid"] = true;
            if (downedUltimateSingularity) tag["downedUltimateSingularity"] = true;
            if (downedCrimsonicPerforators) tag["downedCrimsonicPerforators"] = true;
            if (downedCorruptedHive) tag["downedCorruptedHive"] = true;
            if (downedAstralgelionSlime) tag["downedAstralgelionSlime"] = true;
            if (downedDesertSerpent) tag["downedDesertSerpent"] = true;
            if (downedYaron) tag["downedYaron"] = true;
            if (downedDesertMeg) tag["downedDesertMeg"] = true;
            if (downedTyrantWarrior) tag["downedTyrantWarrior"] = true;
            if (downedCosmicGeneral) tag["downedCosmicGeneral"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedHellfireWarden = tag.ContainsKey("downedHellfireWarden");
            downedThunderWeaver = tag.ContainsKey("downedThunderWeaver");
            downedElectricWeaver = tag.ContainsKey("downedElectricWeaver");
            downedCosmosHarbinger = tag.ContainsKey("downedCosmosHarbinger");
            downedDevourerOfCosmos = tag.ContainsKey("downedDevourerOfCosmos");
            downedYharonBlazingDragon = tag.ContainsKey("downedYharonBlazingDragon");
            bool legacyCosmicMechsDefeated = tag.ContainsKey("downedCosmicMechs");
            downedCosmicAres = tag.ContainsKey("downedCosmicAres") || legacyCosmicMechsDefeated;
            downedCosmicArtemis = tag.ContainsKey("downedCosmicArtemis") || legacyCosmicMechsDefeated;
            downedCosmicApollo = tag.ContainsKey("downedCosmicApollo") || legacyCosmicMechsDefeated;
            downedCosmicMechs = downedCosmicAres && downedCosmicArtemis && downedCosmicApollo;
            downedBrimstoneGoddessCalamitas = tag.ContainsKey("downedBrimstoneGoddessCalamitas");
            downedAstralDeus = tag.ContainsKey("downedAstralDeus");
            downedCosmosSlime = tag.ContainsKey("downedCosmosSlime");
            downedHarbingerOfSeer = tag.ContainsKey("downedHarbingerOfSeer");
            downedHarbingerOfSoul = tag.ContainsKey("downedHarbingerOfSoul");
            downedHarbingerOfSpirit = tag.ContainsKey("downedHarbingerOfSpirit");
            downedHarbingerOfDecay = tag.ContainsKey("downedHarbingerOfDecay");
            downedHarbingerOfDeath = tag.ContainsKey("downedHarbingerOfDeath");
            downedHarbingerOfLies = tag.ContainsKey("downedHarbingerOfLies");
            downedHarbingerOfTruth = tag.ContainsKey("downedHarbingerOfTruth");
            downedHarbingerOfCosmos = tag.ContainsKey("downedHarbingerOfCosmos");
            downedHarbingerOfLife = tag.ContainsKey("downedHarbingerOfLife");
            downedBrimstoneHerald = tag.ContainsKey("downedBrimstoneHerald");
            downedTrueMeleePillar = tag.ContainsKey("downedTrueMeleePillar");
            downedCelestiaPillar = tag.ContainsKey("downedCelestiaPillar");
            downedCosmicPillar = tag.ContainsKey("downedCosmicPillar");
            downedSymphoniaPillar = tag.ContainsKey("downedSymphoniaPillar");
            downedRadiantPillar = tag.ContainsKey("downedRadiantPillar");
            downedNecromancerPillar = tag.ContainsKey("downedNecromancerPillar");
            downedHeartOfCthulhu = tag.ContainsKey("downedHeartOfCthulhu");
            downedCosmosSovereign = tag.ContainsKey("downedCosmosSovereign");
            downedTrueVoid = tag.ContainsKey("downedTrueVoid");
            downedCosmicChampion = tag.ContainsKey("downedCosmicChampion");
            downedCosmicVoid = tag.ContainsKey("downedCosmicVoid");
            downedTrueCosmosVoid = tag.ContainsKey("downedTrueCosmosVoid");
            downedEricPrimordialLeviathan = tag.ContainsKey("downedEricPrimordialLeviathan");
            downedCosmosChampionOfVoid = tag.ContainsKey("downedCosmosChampionOfVoid");
            downedUltimateSingularity = tag.ContainsKey("downedUltimateSingularity");
            downedCrimsonicPerforators = tag.ContainsKey("downedCrimsonicPerforators");
            downedCorruptedHive = tag.ContainsKey("downedCorruptedHive");
            downedAstralgelionSlime = tag.ContainsKey("downedAstralgelionSlime");
            downedDesertSerpent = tag.ContainsKey("downedDesertSerpent");
            downedYaron = tag.ContainsKey("downedYaron");
            downedDesertMeg = tag.ContainsKey("downedDesertMeg");
            downedTyrantWarrior = tag.ContainsKey("downedTyrantWarrior");
            downedCosmicGeneral = tag.ContainsKey("downedCosmicGeneral");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = downedHellfireWarden;
            flags[1] = downedThunderWeaver;
            flags[2] = downedElectricWeaver;
            flags[3] = downedCosmosHarbinger;
            flags[4] = downedDevourerOfCosmos;
            flags[5] = downedYharonBlazingDragon;
            flags[6] = downedCosmicMechs;
            flags[7] = downedBrimstoneGoddessCalamitas;
            writer.Write(flags);
            var cosmicMechFlags = new BitsByte();
            cosmicMechFlags[0] = downedCosmicAres;
            cosmicMechFlags[1] = downedCosmicArtemis;
            cosmicMechFlags[2] = downedCosmicApollo;
            writer.Write(cosmicMechFlags);
            var additionalFlags = new BitsByte();
            additionalFlags[0] = downedAstralDeus;
            additionalFlags[1] = downedCosmosSlime;
            additionalFlags[2] = downedHarbingerOfSeer;
            additionalFlags[3] = downedHarbingerOfSoul;
            additionalFlags[4] = downedHarbingerOfSpirit;
            additionalFlags[5] = downedHarbingerOfDecay;
            additionalFlags[6] = downedHarbingerOfDeath;
            additionalFlags[7] = downedHarbingerOfLies;
            writer.Write(additionalFlags);
            var moreFlags = new BitsByte();
            moreFlags[0] = downedHarbingerOfTruth;
            moreFlags[1] = downedHarbingerOfCosmos;
            moreFlags[2] = downedHarbingerOfLife;
            moreFlags[3] = downedBrimstoneHerald;
            moreFlags[4] = downedHeartOfCthulhu;
            moreFlags[5] = downedCosmosSovereign;
            moreFlags[6] = downedTrueVoid;
            moreFlags[7] = downedCosmicChampion;
            writer.Write(moreFlags);
            var endgameFlags = new BitsByte();
            endgameFlags[0] = downedCosmicVoid;
            endgameFlags[1] = downedTrueCosmosVoid;
            endgameFlags[2] = downedEricPrimordialLeviathan;
            endgameFlags[3] = downedCosmosChampionOfVoid;
            endgameFlags[4] = downedUltimateSingularity;
            writer.Write(endgameFlags);
            var evilBossFlags = new BitsByte();
            evilBossFlags[0] = downedCrimsonicPerforators;
            evilBossFlags[1] = downedCorruptedHive;
            evilBossFlags[2] = downedAstralgelionSlime;
            writer.Write(evilBossFlags);
            var finalFlags = new BitsByte();
            finalFlags[0] = downedYaron;
            writer.Write(finalFlags);
            var preHardmodeFlags = new BitsByte();
            preHardmodeFlags[0] = downedDesertMeg;
            preHardmodeFlags[1] = downedTyrantWarrior;
            preHardmodeFlags[2] = downedCosmicGeneral;
            preHardmodeFlags[3] = downedDesertSerpent;
            writer.Write(preHardmodeFlags);
            var pillarFlags = new BitsByte();
            pillarFlags[0] = downedTrueMeleePillar;
            pillarFlags[1] = downedCelestiaPillar;
            pillarFlags[2] = downedCosmicPillar;
            pillarFlags[3] = downedSymphoniaPillar;
            pillarFlags[4] = downedRadiantPillar;
            pillarFlags[5] = downedNecromancerPillar;
            writer.Write(pillarFlags);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            downedHellfireWarden = flags[0];
            downedThunderWeaver = flags[1];
            downedElectricWeaver = flags[2];
            downedCosmosHarbinger = flags[3];
            downedDevourerOfCosmos = flags[4];
            downedYharonBlazingDragon = flags[5];
            downedCosmicMechs = flags[6];
            downedBrimstoneGoddessCalamitas = flags[7];
            BitsByte cosmicMechFlags = reader.ReadByte();
            downedCosmicAres = cosmicMechFlags[0];
            downedCosmicArtemis = cosmicMechFlags[1];
            downedCosmicApollo = cosmicMechFlags[2];
            downedCosmicMechs = downedCosmicAres && downedCosmicArtemis && downedCosmicApollo;
            BitsByte additionalFlags = reader.ReadByte();
            downedAstralDeus = additionalFlags[0];
            downedCosmosSlime = additionalFlags[1];
            downedHarbingerOfSeer = additionalFlags[2];
            downedHarbingerOfSoul = additionalFlags[3];
            downedHarbingerOfSpirit = additionalFlags[4];
            downedHarbingerOfDecay = additionalFlags[5];
            downedHarbingerOfDeath = additionalFlags[6];
            downedHarbingerOfLies = additionalFlags[7];
            BitsByte moreFlags = reader.ReadByte();
            downedHarbingerOfTruth = moreFlags[0];
            downedHarbingerOfCosmos = moreFlags[1];
            downedHarbingerOfLife = moreFlags[2];
            downedBrimstoneHerald = moreFlags[3];
            downedHeartOfCthulhu = moreFlags[4];
            downedCosmosSovereign = moreFlags[5];
            downedTrueVoid = moreFlags[6];
            downedCosmicChampion = moreFlags[7];
            BitsByte endgameFlags = reader.ReadByte();
            downedCosmicVoid = endgameFlags[0];
            downedTrueCosmosVoid = endgameFlags[1];
            downedEricPrimordialLeviathan = endgameFlags[2];
            downedCosmosChampionOfVoid = endgameFlags[3];
            downedUltimateSingularity = endgameFlags[4];
            BitsByte evilBossFlags = reader.ReadByte();
            downedCrimsonicPerforators = evilBossFlags[0];
            downedCorruptedHive = evilBossFlags[1];
            downedAstralgelionSlime = evilBossFlags[2];
            BitsByte finalFlags = reader.ReadByte();
            downedYaron = finalFlags[0];
            BitsByte preHardmodeFlags = reader.ReadByte();
            downedDesertMeg = preHardmodeFlags[0];
            downedTyrantWarrior = preHardmodeFlags[1];
            downedCosmicGeneral = preHardmodeFlags[2];
            downedDesertSerpent = preHardmodeFlags[3];
            BitsByte pillarFlags = reader.ReadByte();
            downedTrueMeleePillar = pillarFlags[0];
            downedCelestiaPillar = pillarFlags[1];
            downedCosmicPillar = pillarFlags[2];
            downedSymphoniaPillar = pillarFlags[3];
            downedRadiantPillar = pillarFlags[4];
            downedNecromancerPillar = pillarFlags[5];
        }
    }
}
