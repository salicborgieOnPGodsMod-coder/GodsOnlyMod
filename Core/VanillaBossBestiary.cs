using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public class VanillaBossBestiary : GlobalNPC
    {
        public override void SetBestiary(NPC npc, BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            string key = GetProgressionTextKey(npc.type);
            if (key != null)
                bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(key));
        }

        private static string GetProgressionTextKey(int npcType)
        {
            string detail = npcType switch
            {
                NPCID.KingSlime => "VanillaKingSlime",
                NPCID.EyeofCthulhu => "VanillaEye",
                NPCID.EaterofWorldsHead or NPCID.BrainofCthulhu => "VanillaEvil",
                NPCID.QueenBee => "VanillaQueenBee",
                NPCID.SkeletronHead => "VanillaSkeletron",
                NPCID.Deerclops => "VanillaDeerclops",
                NPCID.WallofFlesh => "VanillaWall",
                NPCID.Retinazer or NPCID.Spazmatism or NPCID.TheDestroyer or NPCID.SkeletronPrime => "VanillaMechs",
                NPCID.QueenSlimeBoss => "VanillaQueenSlime",
                NPCID.Plantera => "VanillaPlantera",
                NPCID.Golem => "VanillaGolem",
                NPCID.DukeFishron => "VanillaFishron",
                NPCID.HallowBoss => "VanillaEmpress",
                NPCID.CultistBoss => "VanillaCultist",
                NPCID.MoonLordCore => "VanillaMoonLord",
                NPCID.DD2Betsy or NPCID.MourningWood or NPCID.Pumpking or NPCID.Everscream or NPCID.SantaNK1 or NPCID.IceQueen or NPCID.MartianSaucer or NPCID.PirateShip => "VanillaEventBoss",
                _ => null
            };

            return detail == null ? null : $"Mods.GodsOnlyMod.Bestiary.{detail}";
        }
    }
}
