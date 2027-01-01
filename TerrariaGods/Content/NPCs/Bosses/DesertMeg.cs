using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public class DesertMeg : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/DesertMeg";

        public override void SetDefaults()
        {
            NPC.width = 96;
            NPC.height = 78;
            NPC.damage = 36;
            NPC.defense = 14;
            NPC.lifeMax = 4800;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(245, 195, 85);
            Music = MusicID.Boss1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert,
                new FlavorTextBestiaryInfoElement("An ancient sand-forged leviathan awakened by abyssal tremors beneath the dunes.")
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
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(0f, -180f), 11f, 18f);
            if (NPC.ai[0] % 70f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.SandBallGun, 3, 25f, 10f, 16);
            if (NPC.ai[0] % 200f == 0f)
                BossAIHelper.DashAt(NPC, player.Center, 16f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 15));

        public override void OnKill() => DownedBossSystem.downedDesertMeg = true;
    }
}
