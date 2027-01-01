using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver
{
    [AutoloadBossHead]
    public class ElectricWeaver : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ElectricWeaverPNGs/ElectricWeaverHead";
        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.TheDestroyer;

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
            NPC.damage = 165;
            NPC.defense = 80;
            NPC.lifeMax = 620000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.color = new Color(55, 220, 255);
            Music = MusicID.Boss4;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A living arc of stormlight that hunts through the deep caverns."));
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
            bool charge = NPC.ai[0] % 210f >= 165f;
            Vector2 destination = target.Center + new Vector2(target.Center.X >= NPC.Center.X ? -310f : 310f, charge ? -30f : -180f);
            if (charge && NPC.ai[0] % 210f == 165f)
                NPC.velocity = NPC.DirectionTo(target.Center) * 24f;
            else if (!charge)
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(destination) * 18f, 0.08f);

            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 55f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.MartianTurretBolt, 5, 30f, 15f, 58);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 180f == 0f)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.CursedFlameHostile, 12, 9f, 55, NPC.ai[0] * 0.01f);
        }

        private void SpawnSegments()
        {
            int previousIndex = NPC.whoAmI;
            int bodyType = ModContent.NPCType<ElectricWeaverBody>();
            int tailType = ModContent.NPCType<ElectricWeaverTail>();

            for (int i = 0; i < 18; i++)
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

        public override void OnKill() => DownedBossSystem.downedElectricWeaver = true;
    }

    public class ElectricWeaverBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ElectricWeaverPNGs/ElectricWeaverBody";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 115;
            NPC.defense = 75;
            NPC.lifeMax = 310000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }

    public class ElectricWeaverTail : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/ElectricWeaverPNGs/ElectricWeaverTail";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 100;
            NPC.defense = 70;
            NPC.lifeMax = 260000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }
}
