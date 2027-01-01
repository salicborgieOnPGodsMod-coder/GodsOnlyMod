using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public class CosmosSovereign : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmosSovereign";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 110;
            NPC.height = 110;
            NPC.damage = 280;
            NPC.defense = 115;
            NPC.lifeMax = 2200000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(195, 95, 255);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmosSovereignTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("Ruler of the outer galaxies—wielding the combined fury of Cosmic Mechs, Devourers, and Primordials.")
            });
        }

        public override void OnKill() => DownedBossSystem.downedCosmosSovereign = true;

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2((float)System.Math.Cos(NPC.ai[0] * 0.04f) * 320f, -240f), 24f, 12f);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 40f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.NebulaSphere, 7, 46f, 17f, 88);
            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 105f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ModContent.ProjectileType<AstralSeekingShardProjectile>(), 3, 22f, 15f, 96);

            int dashPhase = (int)NPC.ai[0] % 140;
            if (dashPhase >= 120 && dashPhase < 140)
                NPC.velocity *= 0.94f;
            if (dashPhase == 0)
                BossAIHelper.DashAt(NPC, player.Center, 28f);
        }
    }
}
