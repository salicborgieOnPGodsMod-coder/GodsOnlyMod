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
    public class HeartOfCthulhu : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmosSovereign";
        public override string BossHeadTexture => Texture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 92;
            NPC.height = 92;
            NPC.damage = 210;
            NPC.defense = 90;
            NPC.lifeMax = 540000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 2);
            NPC.color = new Color(210, 45, 75);
            Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A beating fragment of Cthulhu's power, awakened beyond the lunar veil."));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.6f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            bool enraged = NPC.life <= NPC.lifeMax * 0.5f;
            int phaseLength = enraged ? 105 : 150;
            int phase = (int)(NPC.ai[0] / phaseLength) % 3;
            int timer = (int)NPC.ai[0] % phaseLength;

            if (phase == 0)
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.025f) * 270f, -210f), 17f, 17f);
                if (timer % 42 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.CultistBossFireBall, 5, 40f, 14f, 72);
            }
            else if (phase == 1)
            {
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(-NPC.direction * 360f, -100f), 20f, 14f);
                if (timer == 12 || (enraged && timer == 62))
                    BossAIHelper.DashAt(NPC, target.Center, enraged ? 32f : 27f, playSound: false);
                if (timer % 64 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.ShadowBeamHostile, 12, 9f, 70, NPC.ai[0] * 0.025f);
            }
            else
            {
                if (timer == 1)
                    BossAIHelper.TeleportNear(NPC, target.Center, 380f);
                BossAIHelper.HoverTo(NPC, target.Center + new Vector2(0f, -160f), 21f, 15f);
                if (timer % 34 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.DeathLaser, enraged ? 7 : 5, 48f, 16f, 78);
            }

            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Blood, 0f, 0f, 100, default, 1.7f);
                dust.noGravity = true;
            }
        }

        public override void OnKill() => DownedBossSystem.downedHeartOfCthulhu = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 15, 25));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentNebula, 1, 8, 14));
        }
    }
}
