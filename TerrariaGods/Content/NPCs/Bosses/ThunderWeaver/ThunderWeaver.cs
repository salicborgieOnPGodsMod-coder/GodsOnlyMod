using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ThunderWeaver
{
    [AutoloadBossHead]
    public class ThunderWeaver : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ThunderWeaverPNGs/ThunderWeaverHead";
        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.WyvernHead;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 115;
            NPC.defense = 55;
            NPC.lifeMax = 280000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.color = new Color(255, 195, 55);
            Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A storm-forged sky serpent whose thunder rolls ahead of its arrival."));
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

            NPC.ai[0]++;
            Vector2 offset = new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.025f) * 240f, -210f + (float)System.Math.Cos(NPC.ai[0] * 0.018f) * 90f);
            Vector2 destination = target.Center + offset;
            Vector2 desiredVelocity = NPC.DirectionTo(destination) * 19f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.08f);
            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 65f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.CultistBossFireBall, 5, 32f, 13f, 42);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 170f == 0f)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.DeathLaser, 10, 8f, 38, NPC.ai[0] * 0.01f);
        }

        private void SpawnSegments()
        {
            int previousIndex = NPC.whoAmI;
            int bodyType = ModContent.NPCType<ThunderWeaverBody>();
            int tailType = ModContent.NPCType<ThunderWeaverTail>();

            for (int i = 0; i < 12; i++)
            {
                int segmentIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, bodyType);
                if (segmentIndex < 0 || segmentIndex >= Main.maxNPCs)
                    break;

                NPC segment = Main.npc[segmentIndex];
                segment.ai[1] = previousIndex;
                segment.realLife = NPC.whoAmI;
                segment.netUpdate = true;
                previousIndex = segmentIndex;
            }

            int tailIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, tailType);
            if (tailIndex >= 0 && tailIndex < Main.maxNPCs)
            {
                NPC tail = Main.npc[tailIndex];
                tail.ai[1] = previousIndex;
                tail.realLife = NPC.whoAmI;
                tail.netUpdate = true;
            }
        }

        public override void OnKill() => DownedBossSystem.downedThunderWeaver = true;
    }

    public class ThunderWeaverBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ThunderWeaverPNGs/ThunderWeaverBody";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 75;
            NPC.defense = 55;
            NPC.lifeMax = 140000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }

    public class ThunderWeaverTail : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ThunderWeaverPNGs/ThunderWeaverTail";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 65;
            NPC.defense = 50;
            NPC.lifeMax = 120000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }
}
