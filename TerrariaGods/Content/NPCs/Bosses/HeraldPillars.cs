using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public abstract class HeraldPillar : ModNPC
    {
        protected abstract int PillarStyle { get; }
        protected abstract string SpriteName { get; }

        public override string Texture => $"GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/HeraldPillars/{SpriteName}";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 84;
            NPC.height = 128;
            NPC.damage = 115;
            NPC.defense = 90;
            NPC.lifeMax = 135000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 20);
            NPC.color = PillarStyle switch
            {
                0 => new Color(255, 95, 125),
                1 => new Color(115, 235, 255),
                2 => new Color(170, 95, 255),
                3 => new Color(85, 235, 185),
                4 => new Color(255, 225, 100),
                _ => new Color(125, 255, 110)
            };
        }

        public override void AI()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient && PillarStyle == 0 && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                SpawnRemainingPillars();
                NPC.netUpdate = true;
            }

            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            float angle = Main.GameUpdateCount * 0.04f + PillarStyle * MathHelper.TwoPi / 6f;
            float bob = (float)System.Math.Sin(angle) * 30f;
            Vector2 formationOffset = new Vector2((PillarStyle - 2.5f) * 165f, -250f + bob);
            BossAIHelper.HoverTo(NPC, player.Center + formationOffset, 16f, 20f);
            NPC.rotation = (float)System.Math.Sin(angle) * 0.12f;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int shard = ModContent.ProjectileType<AstralSeekingShardProjectile>();
            int tick = (int)NPC.ai[0];
            switch (PillarStyle)
            {
                case 0:
                    if (tick % 72 == 0)
                        BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 5, 44f, 14f, 90);
                    break;
                case 1:
                    if (tick % 112 == 0)
                        BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, shard, 12, 10f, 88, angle);
                    break;
                case 2:
                    if (tick % 55 == 0)
                        BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 3, 18f, 17f, 94);
                    break;
                case 3:
                    if (tick % 86 == 0)
                        BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 7, 64f, 13f, 86);
                    break;
                case 4:
                    if (tick % 100 == 0)
                        BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, shard, 16, 9f, 90, -angle);
                    break;
                default:
                    if (tick % 68 == 0)
                        BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, shard, 4, 34f, 15f, 92);
                    if (tick % 140 == 0)
                        BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, shard, 10, 11f, 96, angle);
                    break;
            }
        }

        private void SpawnRemainingPillars()
        {
            int[] types =
            {
                ModContent.NPCType<CelestiaPillar>(),
                ModContent.NPCType<CosmicPillar>(),
                ModContent.NPCType<SymphoniaPillar>(),
                ModContent.NPCType<RadiantPillar>(),
                ModContent.NPCType<NecromancerPillar>()
            };

            for (int i = 0; i < types.Length; i++)
            {
                int x = (int)NPC.Center.X + (i - 2) * 165 - 42;
                int y = (int)NPC.Center.Y - 250 - 64;
                _ = NPC.NewNPC(NPC.GetSource_FromAI(), x, y, types[i]);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeraldPillarFragment>()));
        }

        public override void OnKill()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                DownedBossSystem.MarkHeraldPillarDefeated(PillarStyle);
        }
    }

    public class TrueMeleePillar : HeraldPillar
    {
        protected override int PillarStyle => 0;
        protected override string SpriteName => "TrueMeleePillar";
    }

    public class CelestiaPillar : HeraldPillar
    {
        protected override int PillarStyle => 1;
        protected override string SpriteName => "CelestiaPillar";
    }

    public class CosmicPillar : HeraldPillar
    {
        protected override int PillarStyle => 2;
        protected override string SpriteName => "CosmicPillar";
    }

    public class SymphoniaPillar : HeraldPillar
    {
        protected override int PillarStyle => 3;
        protected override string SpriteName => "SymphoniaPillar";
    }

    public class RadiantPillar : HeraldPillar
    {
        protected override int PillarStyle => 4;
        protected override string SpriteName => "RadiantPillar";
    }

    public class NecromancerPillar : HeraldPillar
    {
        protected override int PillarStyle => 5;
        protected override string SpriteName => "NecromancerPillar";
    }
}
