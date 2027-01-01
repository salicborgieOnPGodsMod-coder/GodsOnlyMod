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

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public class CosmicGeneral : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicGeneral";

        public override void SetDefaults()
        {
            NPC.width = 96;
            NPC.height = 78;
            NPC.damage = 46;
            NPC.defense = 22;
            NPC.lifeMax = 18000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(135, 160, 255);
            Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("Supreme tactician of the void fleet, striking with pinpoint cosmic laser volleys.")
            });
        }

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
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(0f, -260f), 18f, 14f);
            if (NPC.ai[0] % 55f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.NebulaLaser, 5, 34f, 16f, 20);
            if (NPC.ai[0] % 220f == 0f)
            {
                BossAIHelper.TeleportNear(NPC, player.Center, 360f);
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.NebulaSphere, 12, 11f, 18, 0f);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 40, 65));

        public override void OnKill() => DownedBossSystem.downedCosmicGeneral = true;
    }
}
