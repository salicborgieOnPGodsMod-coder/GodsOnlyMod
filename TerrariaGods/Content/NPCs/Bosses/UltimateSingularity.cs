using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class UltimateSingularity : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/UltimateSingularity";
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/UltimateSingularity_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 150;
            NPC.height = 150;
            NPC.damage = 360;
            NPC.defense = 190;
            NPC.lifeMax = 3500000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 5);
            NPC.color = new Color(180, 90, 255);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/UltimateSingularityTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("The final collapse of every star and god, awakened only after the worlds' greatest trials.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.6f;
                NPC.EncourageDespawn(10);
                return;
            }

            int phase = NPC.life > NPC.lifeMax * 0.66f ? 0 : NPC.life > NPC.lifeMax * 0.33f ? 1 : 2;
            if ((int)NPC.localAI[0] != phase)
            {
                NPC.localAI[0] = phase;
                NPC.ai[0] = 0f;
                NPC.netUpdate = true;
            }

            NPC.ai[0]++;
            int timer = (int)NPC.ai[0];
            float rotation = Main.GameUpdateCount * (phase == 2 ? 0.055f : 0.03f);
            Vector2 orbit = new Vector2((float)System.Math.Cos(rotation) * (phase == 2 ? 300f : 220f), (float)System.Math.Sin(rotation * 1.4f) * 120f);
            BossAIHelper.HoverTo(NPC, player.Center + orbit + new Vector2(0f, -210f), phase == 2 ? 26f : 19f, 15f);
            NPC.rotation = NPC.DirectionTo(player.Center).ToRotation() + MathHelper.PiOver2;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int shard = ModContent.ProjectileType<AstralSeekingShardProjectile>();
            if (phase == 0)
            {
                if (timer % 48 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 5, 42f, 16f, 115);
                if (timer % 105 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.NebulaSphere, 12, 9f, 110, rotation);
            }
            else if (phase == 1)
            {
                if (timer % 38 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 7, 58f, 17f, 125);
                if (timer % 95 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.DeathLaser, 16, 8f, 120, -rotation);
                if (timer % 130 == 20)
                    BossAIHelper.DashAt(NPC, player.Center, 30f, playSound: false);
            }
            else
            {
                if (timer == 1 || timer == 90)
                    BossAIHelper.TeleportNear(NPC, player.Center, 390f);
                if (timer % 26 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 5, 36f, 20f, 138);
                if (timer % 70 == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.NebulaSphere, 20, 11f, 130, rotation);
                if (timer % 115 == 35)
                    BossAIHelper.DashAt(NPC, player.Center, 36f, playSound: false);
            }

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, 0f, 0f, 120, new Color(215, 145, 255), 2f);
                dust.noGravity = true;
            }
        }

        public override void OnKill() => DownedBossSystem.downedUltimateSingularity = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UltimateSingularityCore>()));
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 35, 50));
        }
    }
}
