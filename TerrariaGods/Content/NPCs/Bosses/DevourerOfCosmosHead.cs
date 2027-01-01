using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos
{
    [AutoloadBossHead]
    public class DevourerOfCosmosHead : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/DevourerOfCosmosPNGs/DevourerOfCosmosHead";

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.TheDestroyer;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 24;
            NPC.damage = 190;
            NPC.defense = 75;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 3);
            NPC.color = new Color(215, 70, 255);

            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmicApocalypseTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("Awakened beyond the Cosmos Sovereign, this reality-rending leviathan devours stars whole.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (NPC.localAI[0] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int previousIndex = NPC.whoAmI;
                int bodyType = ModContent.NPCType<DevourerOfCosmosBody>();
                int tailType = ModContent.NPCType<DevourerOfCosmosTail>();

                for (int i = 0; i < 26; i++)
                {
                    int nextIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, bodyType, NPC.whoAmI);
                    if (nextIndex < 0 || nextIndex >= Main.maxNPCs)
                        break;

                    NPC segment = Main.npc[nextIndex];
                    segment.ai[0] = 0f;
                    segment.ai[1] = previousIndex;
                    segment.realLife = NPC.whoAmI;
                    segment.netUpdate = true;
                    Main.npc[previousIndex].ai[0] = nextIndex;
                    Main.npc[previousIndex].netUpdate = true;
                    previousIndex = nextIndex;
                }

                int tailIndex = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, tailType, NPC.whoAmI);
                if (tailIndex >= 0 && tailIndex < Main.maxNPCs)
                {
                    NPC tail = Main.npc[tailIndex];
                    tail.ai[0] = 0f;
                    tail.ai[1] = previousIndex;
                    tail.realLife = NPC.whoAmI;
                    tail.netUpdate = true;
                    Main.npc[previousIndex].ai[0] = tailIndex;
                    Main.npc[previousIndex].netUpdate = true;
                }

                NPC.localAI[0] = 1f;
                NPC.netUpdate = true;
            }

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[2]++;
            float orbit = (float)System.Math.Sin(NPC.ai[2] * 0.025f) * 170f;
            Vector2 destination = player.Center + new Vector2(0f, -260f + orbit);
            Vector2 direction = destination - NPC.Center;
            if (direction.LengthSquared() > 0f)
                direction.Normalize();
            NPC.velocity = (NPC.velocity * 19f + direction * 24f) / 20f;
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            NPC.spriteDirection = NPC.direction = NPC.velocity.X >= 0f ? 1 : -1;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[2] % 60f == 0f)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.NebulaSphere, 5, 36f, 15f, 65);

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[2] % 180f == 0f)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.ShadowBeamHostile, 12, 12f, 60, NPC.ai[2] * 0.02f);
        }

        public override void OnKill() => DownedBossSystem.downedDevourerOfCosmos = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 50, 80));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalGodslayer>(), 2));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
