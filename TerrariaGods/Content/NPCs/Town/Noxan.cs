using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Town
{
    [AutoloadHead]
    public class Noxan : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Town/Noxan";
        public override string HeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Town/Noxan_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 30;
            NPCID.Sets.AttackAverageChance[Type] = 20;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 35;
            NPC.defense = 25;
            NPC.lifeMax = 500;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => NPC.downedPlantBoss;

        public override List<string> SetNPCNameList() => new List<string> { "Noxan" };

        public override string GetChat()
        {
            WeightedRandom<string> dialogue = new WeightedRandom<string>();
            dialogue.Add("Plantera's roots have awakened the oldest life in this jungle.");
            dialogue.Add("The petals carry the strength of the living jungle. Use them wisely.");
            dialogue.Add("Even Chaos cannot extinguish nature; it only makes it fight back.");
            return dialogue;
        }
    }
}
