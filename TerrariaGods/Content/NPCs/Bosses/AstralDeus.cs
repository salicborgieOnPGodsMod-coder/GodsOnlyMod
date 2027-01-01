using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class AstralDeus : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralDeusHead";
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralDeusHead";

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
            NPC.damage = 180;
            NPC.defense = 85;
            NPC.lifeMax = 720000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 2);
            NPC.color = new Color(155, 90, 255);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/AstralDeusTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("An ancient astral serpent that guards the sleeping veins of Astral Ore."));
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
            bool phaseTwo = NPC.life < NPC.lifeMax * 0.5f;
            Vector2 orbit = new Vector2(
                (float)System.Math.Sin(NPC.ai[0] * 0.022f) * 300f,
                -200f + (float)System.Math.Cos(NPC.ai[0] * 0.017f) * 100f);
            Vector2 destination = target.Center + orbit;
            float speed = phaseTwo ? 25f : 19f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(destination) * speed, phaseTwo ? 0.11f : 0.08f);
            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (phaseTwo ? 42f : 60f) == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.NebulaSphere, phaseTwo ? 7 : 5, 40f, phaseTwo ? 17f : 14f, phaseTwo ? 75 : 60);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (phaseTwo ? 140f : 190f) == 0f)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.ShadowBeamHostile, phaseTwo ? 16 : 12, phaseTwo ? 11f : 9f, phaseTwo ? 70 : 55, NPC.ai[0] * 0.02f);
        }

        private void SpawnSegments()
        {
            int previousIndex = NPC.whoAmI;
            int bodyType = ModContent.NPCType<AstralDeusBody>();
            int tailType = ModContent.NPCType<AstralDeusTail>();

            for (int i = 0; i < 20; i++)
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

        public override void OnKill() => AstralOreUnlockSystem.UnlockAstralOre();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralBar>(), 1, 20, 35));
        }
    }

    public class AstralDeusBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralDeusBody";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 115;
            NPC.defense = 80;
            NPC.lifeMax = 360000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }

    public class AstralDeusTail : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralDeusTail";

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true });

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 100;
            NPC.defense = 75;
            NPC.lifeMax = 300000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.dontCountMe = true;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override void AI() => WormLinkHelper.FollowParent(NPC);
    }
}
