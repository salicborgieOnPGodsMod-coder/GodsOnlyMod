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
    public class CrimsonicPerforators : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.BrainofCthulhu;
        public override string BossHeadTexture => Texture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 112;
            NPC.height = 90;
            NPC.damage = 35;
            NPC.defense = 14;
            NPC.lifeMax = 5800;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(gold: 20);
            NPC.color = new Color(210, 35, 65);
            Music = MusicID.Boss2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A crimson drilling swarm fused into one relentless predator."));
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
            bool phaseTwo = NPC.life <= NPC.lifeMax * 0.5f;
            int phase = (int)(NPC.ai[0] / (phaseTwo ? 100f : 150f)) % 3;
            int timer = (int)NPC.ai[0] % (phaseTwo ? 100 : 150);
            Vector2 sideOrbit = target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.027f) * 260f, -120f);

            if (phase == 0)
            {
                BossAIHelper.HoverTo(NPC, sideOrbit, phaseTwo ? 17f : 13f, 15f);
                if (timer % (phaseTwo ? 32 : 48) == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.BallofFire, phaseTwo ? 5 : 3, 32f, phaseTwo ? 10f : 8f, 18);
            }
            else if (phase == 1)
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(-NPC.direction * 330f, -40f), 17f, 12f);
                if (timer == 12 || (phaseTwo && timer == 58))
                    BossAIHelper.DashAt(NPC, target.Center, phaseTwo ? 25f : 20f, playSound: false);
                if (timer % 60 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.BloodShot, phaseTwo ? 12 : 8, phaseTwo ? 8f : 6f, 18);
            }
            else
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(0f, -250f), 16f, 18f);
                if (timer % (phaseTwo ? 28 : 40) == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.BloodShot, phaseTwo ? 7 : 5, 58f, 9f, 20);
            }

            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;
        }

        public override void OnKill() => DownedBossSystem.downedCrimsonicPerforators = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.CrimtaneOre, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.Vertebrae, 1, 12, 20));
        }
    }
}
