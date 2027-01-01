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
using GodsOnlyMod.TerrariaGods.Content.Items.Placeable;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public class TyrantWarrior : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/TyrantWarrior";

        public override void SetDefaults()
        {
            NPC.width = 88;
            NPC.height = 96;
            NPC.damage = 40;
            NPC.defense = 18;
            NPC.lifeMax = 14000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(255, 110, 65);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/TyrantWarriorTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("A ruthless warlord clad in molten abyssal plate who commands legions of hellfire.")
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
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(220f, -150f), 14f, 16f);
            if (NPC.ai[0] % 65f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.CultistBossFireBall, 4, 30f, 13f, 17);
            if (NPC.ai[0] % 180f == 0f)
            {
                BossAIHelper.DashAt(NPC, player.Center, 18f);
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.GreekFire1, 10, 9f, 15, 0f);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 20, 35));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ElectricOre>(), 1, 50, 65));
        }

        public override void OnKill() => DownedBossSystem.downedTyrantWarrior = true;
    }
}
