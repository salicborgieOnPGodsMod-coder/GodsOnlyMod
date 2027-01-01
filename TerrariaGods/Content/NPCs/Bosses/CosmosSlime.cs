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
    public class CosmosSlime : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmosSlime";
        public override string BossHeadTexture => Texture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 128;
            NPC.height = 104;
            NPC.damage = 35;
            NPC.defense = 15;
            NPC.lifeMax = 7500;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.color = new Color(110, 85, 210);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmosSlimeTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("A living cosmic mass that bends starlight into hostile shapes."));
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

            NPC.ai[0]++;
            bool enraged = NPC.life <= NPC.lifeMax * 0.5f;
            float orbitX = (float)System.Math.Sin(NPC.ai[0] * 0.018f) * 240f;
            Vector2 destination = target.Center + new Vector2(orbitX, -190f);
            BossAIHelper.HoverTo(NPC, destination, enraged ? 18f : 14f, 20f);
            NPC.rotation = NPC.velocity.X * 0.012f;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (enraged ? 42f : 58f) == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileID.NebulaSphere, enraged ? 7 : 5, 42f, enraged ? 15f : 12f, enraged ? 18 : 14);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (enraged ? 120f : 170f) == 0f)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.ShadowBeamHostile, enraged ? 16 : 12, enraged ? 10f : 8f, enraged ? 18 : 14, NPC.ai[0] * 0.025f);

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, 0f, 0f, 100, default, 1.5f);
                dust.noGravity = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.PinkGel, 1, 35, 60));
        }

        public override void OnKill() => DownedBossSystem.downedCosmosSlime = true;
    }
}
