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
    public class CorruptedHive : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.EaterofSouls;
        public override string BossHeadTexture => Texture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 100;
            NPC.damage = 38;
            NPC.defense = 16;
            NPC.lifeMax = 7200;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(gold: 25);
            NPC.color = new Color(120, 70, 180);
            Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A corrupted nest given a single will, sending its blighted brood after intruders."));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.45f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            bool phaseTwo = NPC.life <= NPC.lifeMax * 0.5f;
            int phase = (int)(NPC.ai[0] / (phaseTwo ? 100f : 150f)) % 3;
            int timer = (int)NPC.ai[0] % (phaseTwo ? 100 : 150);
            float orbit = NPC.ai[0] * 0.022f;

            if (phase == 0)
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2((float)System.Math.Sin(orbit) * 300f, -210f), 13f, 20f);
                if (timer % (phaseTwo ? 36 : 52) == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.CursedFlameHostile, 3, 26f, 8f, 18);
            }
            else if (phase == 1)
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(-NPC.direction * 350f, -30f), 16f, 14f);
                if (timer == 10 || (phaseTwo && timer == 58))
                    BossAIHelper.DashAt(NPC, target.Center, phaseTwo ? 23f : 19f, playSound: false);
                if (timer % 66 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.CursedFlameHostile, phaseTwo ? 14 : 10, 7f, 18, orbit);
            }
            else
            {
                if (timer == 1 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        Vector2 spawnPosition = NPC.Center + new Vector2(i * 44f, NPC.height * 0.3f);
                        int minion = NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, NPCID.EaterofSouls);
                        if (minion >= 0 && minion < Main.maxNPCs)
                        {
                            Main.npc[minion].velocity = new Vector2(i * 2f, -4f);
                            Main.npc[minion].netUpdate = true;
                        }
                    }
                }

                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(0f, -280f), 16f, 18f);
                if (timer % (phaseTwo ? 30 : 42) == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.CursedFlameHostile, phaseTwo ? 5 : 3, 50f, 10f, 20);
            }

            NPC.rotation = NPC.velocity.X * 0.02f;
        }

        public override void OnKill() => DownedBossSystem.downedCorruptedHive = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.DemoniteOre, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.ShadowScale, 1, 12, 20));
        }
    }
}
