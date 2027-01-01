using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class DesertSerpent : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/DesertSerpent";
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/DesertSerpent_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 96;
            NPC.height = 78;
            NPC.damage = 35;
            NPC.defense = 14;
            NPC.lifeMax = 6200;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 8f;
            NPC.value = Item.buyPrice(gold: 20);
            Music = MusicID.Boss2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A sand-swimming serpent that bursts from the dunes to hunt by starlight."));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.4f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            bool enraged = NPC.life <= NPC.lifeMax / 2;
            float orbit = (float)System.Math.Sin(NPC.ai[0] * 0.025f) * 200f;
            BossAIHelper.HoverTo(NPC, target.Center + new Vector2(orbit, -120f), enraged ? 15f : 11f, 18f);
            NPC.rotation = NPC.velocity.X * 0.018f;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (NPC.ai[0] % (enraged ? 55f : 80f) == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.SandBallGun, enraged ? 5 : 3, 28f, 10f, enraged ? 16 : 12);
            if (NPC.ai[0] % (enraged ? 160f : 220f) == 0f)
                BossAIHelper.DashAt(NPC, target.Center, enraged ? 17f : 14f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ItemID.SharkFin, 1, 8, 14));

        public override void OnKill() => DownedBossSystem.downedDesertSerpent = true;
    }
}
