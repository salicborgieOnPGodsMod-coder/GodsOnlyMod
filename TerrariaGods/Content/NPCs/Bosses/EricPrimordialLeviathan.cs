using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class EricPrimordialLeviathan : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/EricPrimordialLeviathanPNGs/EricPrimordialLeviathanHead";
        public override string BossHeadTexture => Texture;

        public static bool CanSummonAt(Player player)
        {
            int tileY = (int)(player.Center.Y / 16f);
            return NPC.downedMoonlord
                && player.InModBiome<VoidDepthsBiome>()
                && tileY >= Main.maxTilesY - 250;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 48;
            NPC.damage = 270;
            NPC.defense = 140;
            NPC.lifeMax = 1250000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 3);
            NPC.color = new Color(49, 205, 190);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmicApocalypseTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("An ancient abyssal leviathan whose armored body coils through the lightless floor of the Void Depths."));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            if (NPC.localAI[0] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                SpawnSegments();
                NPC.localAI[0] = 1f;
                NPC.netUpdate = true;
            }

            NPC.realLife = NPC.whoAmI;
            NPC.ai[0]++;

            float nextPhase = NPC.life <= NPC.lifeMax * 0.2f ? 2f : NPC.life <= NPC.lifeMax * 0.5f ? 1f : 0f;
            if (NPC.ai[3] != nextPhase)
            {
                NPC.ai[3] = nextPhase;
                NPC.netUpdate = true;
                if (Main.netMode != NetmodeID.Server)
                    PlayPhaseChangeEffect((int)nextPhase);
            }

            int phase = (int)NPC.ai[3];
            float angle = NPC.ai[0] * (phase == 2 ? 0.048f : phase == 1 ? 0.034f : 0.022f);
            float orbitX = phase == 2 ? 500f : phase == 1 ? 420f : 330f;
            float orbitY = phase == 2 ? 280f : phase == 1 ? 230f : 170f;
            float speed = phase == 2 ? 32f : phase == 1 ? 26f : 20f;
            float inertia = phase == 2 ? 0.16f : phase == 1 ? 0.12f : 0.08f;
            Vector2 destination = target.Center + new Vector2((float)System.Math.Sin(angle) * orbitX, (float)System.Math.Cos(angle * 1.4f) * orbitY);
            Vector2 desiredVelocity = NPC.DirectionTo(destination) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, inertia);
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = NPC.velocity.X >= 0f ? 1 : -1;

            int fanCadence = phase == 2 ? 28 : phase == 1 ? 42 : 58;
            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % fanCadence == 0f)
            {
                int fanCount = phase == 2 ? 9 : phase == 1 ? 7 : 5;
                float fanSpread = phase == 2 ? 48f : phase == 1 ? 42f : 35f;
                float fanSpeed = phase == 2 ? 22f : phase == 1 ? 19f : 16f;
                int fanDamage = phase == 2 ? 135 : phase == 1 ? 115 : 100;
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.CultistBossFireBall, fanCount, fanSpread, fanSpeed, fanDamage);
            }

            int ringCadence = phase == 2 ? 85 : phase == 1 ? 125 : 175;
            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % ringCadence == 0f)
            {
                int ringCount = phase == 2 ? 24 : phase == 1 ? 18 : 14;
                float ringSpeed = phase == 2 ? 13f : phase == 1 ? 11f : 9f;
                int ringDamage = phase == 2 ? 125 : phase == 1 ? 115 : 105;
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.ShadowBeamHostile, ringCount, ringSpeed, ringDamage, NPC.ai[0] * 0.025f);
            }
        }

        private void PlayPhaseChangeEffect(int phase)
        {
            int dustType = phase == 2 ? DustID.PurpleTorch : DustID.BlueTorch;
            for (int i = 0; i < 36; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(8f, 8f);
                int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, dustType, velocity.X, velocity.Y);
                Main.dust[dustIndex].velocity = velocity;
                Main.dust[dustIndex].noGravity = true;
            }
        }

        private void SpawnSegments()
        {
            NPC.realLife = NPC.whoAmI;
            int previousIndex = NPC.whoAmI;
            int bodyType = ModContent.NPCType<EricPrimordialLeviathanBody>();
            int tailType = ModContent.NPCType<EricPrimordialLeviathanTail>();

            for (int i = 0; i < 22; i++)
            {
                int segmentIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, bodyType);
                if (segmentIndex < 0 || segmentIndex >= Main.maxNPCs)
                    return;

                NPC segment = Main.npc[segmentIndex];
                segment.ai[1] = previousIndex;
                segment.realLife = NPC.whoAmI;
                segment.netUpdate = true;
                Main.npc[previousIndex].ai[0] = segmentIndex;
                Main.npc[previousIndex].netUpdate = true;
                previousIndex = segmentIndex;
            }

            int tailIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, tailType);
            if (tailIndex < 0 || tailIndex >= Main.maxNPCs)
                return;

            NPC tail = Main.npc[tailIndex];
            tail.ai[1] = previousIndex;
            tail.realLife = NPC.whoAmI;
            tail.netUpdate = true;
            Main.npc[previousIndex].ai[0] = tailIndex;
            Main.npc[previousIndex].netUpdate = true;
        }

        public override void OnKill() => DownedBossSystem.downedEricPrimordialLeviathan = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidScale>(), 1, 35, 55));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidOre>(), 1, 35, 55));
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 20, 35));
        }
    }

    public class EricPrimordialLeviathanBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/EricPrimordialLeviathanPNGs/EricPrimordialLeviathanBody";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 38;
            NPC.height = 38;
            NPC.damage = 185;
            NPC.defense = 115;
            NPC.lifeMax = 1250000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC, 31f);
    }

    public class EricPrimordialLeviathanTail : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/EricPrimordialLeviathanPNGs/EricPrimordialLeviathanTail";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 38;
            NPC.height = 38;
            NPC.damage = 155;
            NPC.defense = 100;
            NPC.lifeMax = 1250000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC, 31f);
    }
}
