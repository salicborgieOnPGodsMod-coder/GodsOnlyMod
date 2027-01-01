using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class AstralgelionSlime : ModNPC
    {
        private const int AttackInterval = 46;
        private static readonly int[] AttacksPerPhase = { 8, 10, 13 };

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralgelionSlime";
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralgelionSlime_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 132;
            NPC.height = 104;
            NPC.damage = 155;
            NPC.defense = 72;
            NPC.lifeMax = 590000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.color = new Color(154, 86, 231);
            // Astralgelion has no dedicated music asset: use vanilla lunar boss music.
            Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A star-fed slime whose three unstable cores distort the caverns around it."));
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

            int phase = NPC.life > NPC.lifeMax * 0.66f ? 0 : NPC.life > NPC.lifeMax * 0.33f ? 1 : 2;
            if ((int)NPC.ai[2] != phase)
            {
                NPC.ai[2] = phase;
                NPC.ai[1] = 0f;
                NPC.netUpdate = true;
            }

            NPC.ai[0]++;
            NPC.ai[1]++;
            int attackCount = AttacksPerPhase[phase];
            int attack = (int)(NPC.ai[1] / AttackInterval) % attackCount;
            int attackTimer = (int)NPC.ai[1] % AttackInterval;
            bool finalPhase = phase == 2;

            Vector2 orbit = new Vector2((float)System.Math.Sin(NPC.ai[0] * (finalPhase ? 0.038f : 0.026f)) * (phase == 0 ? 210f : 300f), -170f + (float)System.Math.Cos(NPC.ai[0] * 0.019f) * 80f);
            BossAIHelper.HoverTo(NPC, target.Center + orbit, finalPhase ? 21f : 16f, 18f);
            NPC.rotation = NPC.velocity.X * 0.014f;

            if (attackTimer == 1)
                RunAttack(target, phase, attack);

            if (Main.rand.NextBool(3))
            {
                Dust mote = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, 0f, 0f, 100, new Color(188, 137, 255), 1.4f);
                mote.noGravity = true;
            }
        }

        private void RunAttack(Player target, int phase, int attack)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int damage = phase == 2 ? 54 : phase == 1 ? 46 : 38;
            int bolt = ProjectileID.ShadowBeamHostile;
            switch (phase)
            {
                case 0:
                    switch (attack)
                    {
                        case 0: Fan(target, ProjectileID.NebulaSphere, 3, 22f, 10f, damage); break;
                        case 1: Ring(bolt, 8, 6f, damage); break;
                        case 2: Dash(target, 17f); break;
                        case 3: Fan(target, ProjectileID.PurpleLaser, 5, 38f, 9f, damage); break;
                        case 4: Ring(ProjectileID.NebulaSphere, 10, 5f, damage, MathHelper.PiOver4); break;
                        case 5: Fan(target, bolt, 1, 0f, 13f, damage); break;
                        case 6: Dash(target, 19f); Ring(bolt, 6, 5f, damage, MathHelper.PiOver4); break;
                        case 7: Fan(target, ProjectileID.PurpleLaser, 3, 70f, 8f, damage); break;
                    }
                    break;
                case 1:
                    switch (attack)
                    {
                        case 0: Fan(target, ProjectileID.NebulaSphere, 5, 30f, 11f, damage); break;
                        case 1: Ring(bolt, 12, 7f, damage); break;
                        case 2: Dash(target, 21f); break;
                        case 3: Fan(target, ProjectileID.PurpleLaser, 7, 48f, 10f, damage); break;
                        case 4: Ring(ProjectileID.NebulaSphere, 14, 6f, damage, NPC.ai[0] * 0.05f); break;
                        case 5: Fan(target, bolt, 3, 15f, 14f, damage); break;
                        case 6: BossAIHelper.TeleportNear(NPC, target.Center, 360f); Ring(bolt, 8, 6f, damage); break;
                        case 7: Fan(target, ProjectileID.PurpleLaser, 5, 80f, 9f, damage); break;
                        case 8: Dash(target, 23f); Fan(target, bolt, 3, 35f, 10f, damage); break;
                        case 9: Ring(ProjectileID.NebulaSphere, 16, 7f, damage, MathHelper.PiOver4); break;
                    }
                    break;
                default:
                    switch (attack)
                    {
                        case 0: Fan(target, ProjectileID.NebulaSphere, 7, 38f, 13f, damage); break;
                        case 1: Ring(bolt, 16, 8f, damage); break;
                        case 2: Dash(target, 26f); break;
                        case 3: Fan(target, ProjectileID.PurpleLaser, 9, 58f, 11f, damage); break;
                        case 4: Ring(ProjectileID.NebulaSphere, 20, 7f, damage, NPC.ai[0] * 0.06f); break;
                        case 5: Fan(target, bolt, 5, 18f, 16f, damage); break;
                        case 6: BossAIHelper.TeleportNear(NPC, target.Center, 440f); Fan(target, ProjectileID.PurpleLaser, 5, 32f, 12f, damage); break;
                        case 7: Fan(target, ProjectileID.PurpleLaser, 7, 95f, 10f, damage); break;
                        case 8: Dash(target, 29f); Ring(bolt, 10, 7f, damage, MathHelper.PiOver4); break;
                        case 9: Ring(ProjectileID.NebulaSphere, 18, 9f, damage, -NPC.ai[0] * 0.04f); break;
                        case 10: Fan(target, bolt, 1, 0f, 18f, damage); Fan(target, ProjectileID.PurpleLaser, 5, 42f, 10f, damage); break;
                        case 11: BossAIHelper.TeleportNear(NPC, target.Center, 520f); Ring(bolt, 14, 8f, damage); break;
                        case 12: Dash(target, 32f); Fan(target, ProjectileID.NebulaSphere, 7, 64f, 11f, damage); break;
                    }
                    break;
            }
        }

        private void Fan(Player target, int projectileType, int count, float spread, float speed, int damage) =>
            BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, projectileType, count, spread, speed, damage);

        private void Ring(int projectileType, int count, float speed, int damage, float angle = 0f) =>
            BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, projectileType, count, speed, damage, angle);

        private void Dash(Player target, float speed) => BossAIHelper.DashAt(NPC, target.Center, speed, playSound: false);

        public override void OnKill() => DownedBossSystem.downedAstralgelionSlime = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.PinkGel, 1, 45, 75));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralBar>(), 1, 12, 20));
        }
    }
}
