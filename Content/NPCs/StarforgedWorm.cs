using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public abstract class VoidWormHeadBase : ModNPC
    {
        protected abstract bool IsBrood { get; }
        protected abstract int TotalSegments { get; }
        protected abstract int HeadLife { get; }
        protected abstract float BodyScale { get; }

        public override void SetDefaults()
        {
            if (!IsBrood)
                Music = MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/EndlessGod");

            NPC.width = IsBrood ? 54 : 86;
            NPC.height = IsBrood ? 54 : 86;
            NPC.damage = IsBrood ? 55 : 120;
            NPC.defense = IsBrood ? 25 : 50;
            NPC.lifeMax = HeadLife;
            NPC.boss = !IsBrood;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
            NPC.npcSlots = IsBrood ? 1f : 12f;
            NPC.value = IsBrood ? 0f : Item.buyPrice(gold: 100);
            NPC.scale = BodyScale;
        }

        public override void AI()
        {
            if (NPC.ai[1] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (!SpawnBodyChain())
                {
                    NPC.active = false;
                    return;
                }
                NPC.ai[1] = 1f;
                NPC.netUpdate = true;
            }

            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.2f;
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 2;
            NPC.localAI[0]++;
            if (!IsBrood && NPC.localAI[0] <= 180f)
            {
                NPC.velocity *= 0.94f;
                if (NPC.localAI[0] == 1f && Main.netMode != NetmodeID.Server)
                {
                    Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.VoidWorm"), new Color(178, 126, 238));
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
                return;
            }

            NPC.ai[2]++;
            float lifeRatio = NPC.life / (float)NPC.lifeMax;
            int phase = lifeRatio <= 0.3f ? 2 : lifeRatio <= 0.7f ? 1 : 0;
            if (!IsBrood && phase > (int)NPC.localAI[1])
            {
                NPC.localAI[1] = phase;
                if (Main.netMode != NetmodeID.Server)
                {
                    string phaseKey = phase == 1
                        ? "Mods.GodsOnlyMod.BossAnnouncements.VoidWormPhaseTwo"
                        : "Mods.GodsOnlyMod.BossAnnouncements.VoidWormPhaseThree";
                    Main.NewText(Language.GetTextValue(phaseKey), new Color(190, 110, 255));
                }
            }

            float speed = IsBrood ? 13f : 16f + phase * 4f;
            float weave = (float)System.Math.Sin(NPC.ai[2] * (0.028f + phase * 0.009f)) * (0.22f + phase * 0.08f);
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY).RotatedBy(weave);
            Vector2 desiredVelocity = direction * speed;
            float inertia = IsBrood ? 25f : 25f - phase * 4f;
            NPC.velocity = (NPC.velocity * (inertia - 1f) + desiredVelocity) / inertia;
            NPC.rotation = NPC.velocity.ToRotation();

            if (!IsBrood && Main.netMode != NetmodeID.MultiplayerClient)
                SpawnBroodAtThresholds();

            int attackInterval = IsBrood ? 110 : 82 - phase * 18;
            if (NPC.ai[2] % attackInterval == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int attackPattern = (int)(NPC.ai[2] / attackInterval) % 4;
                if (IsBrood || phase == 0 || (phase == 1 && attackPattern % 2 == 0))
                    FireScaleBurst(target, phase);
                else if ((phase == 1 && attackPattern == 1) || (phase == 2 && attackPattern == 0))
                    FireVoidOrbVolley(target, phase);
                else if (phase == 2 && attackPattern == 1)
                    FireVoidLaserFan(target);
                else if (phase == 2 && attackPattern == 2)
                {
                    NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 28f;
                    NPC.netUpdate = true;
                }
                else
                    FireScaleBurst(target, phase);
            }
        }

        private bool SpawnBodyChain()
        {
            int requiredFreeSlots = TotalSegments - 1;
            int freeSlots = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (!Main.npc[i].active)
                    freeSlots++;
            }

            if (freeSlots < requiredFreeSlots)
            {
                if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.WormNeedsRoom"), Color.White);
                return false;
            }

            int previousIndex = NPC.whoAmI;
            Vector2 forward = NPC.velocity.SafeNormalize(Vector2.UnitY);
            float spacing = 58f * BodyScale * 0.7f;
            for (int segment = 1; segment < TotalSegments; segment++)
            {
                int segmentType = segment == TotalSegments - 1
                    ? ModContent.NPCType<VoidWormTail>()
                    : ModContent.NPCType<VoidWormBody>();
                int index = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, segmentType);
                if (index < 0 || index >= Main.maxNPCs)
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        if (Main.npc[i].active && Main.npc[i].realLife == NPC.whoAmI && Main.npc[i].whoAmI != NPC.whoAmI)
                            Main.npc[i].active = false;
                    }
                    return false;
                }

                NPC body = Main.npc[index];
                body.scale = BodyScale;
                body.Center = NPC.Center - forward * spacing * segment;
                body.ai[0] = previousIndex;
                body.ai[1] = NPC.whoAmI;
                body.ai[2] = segment;
                body.realLife = NPC.whoAmI;
                body.lifeMax = NPC.lifeMax;
                body.life = NPC.life;
                body.netUpdate = true;
                previousIndex = index;
            }

            return true;
        }

        private void SpawnBroodAtThresholds()
        {
            int spawned = (int)NPC.ai[3];
            if (spawned >= 2)
                return;

            float threshold = spawned == 0 ? 0.7f : 0.3f;
            if (NPC.life / (float)NPC.lifeMax > threshold)
                return;

            int freeSlots = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (!Main.npc[i].active)
                    freeSlots++;
            }

            if (freeSlots < 20)
                return;

            int offset = spawned == 0 ? -180 : 180;
            int index = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + offset, (int)NPC.Center.Y - 120, ModContent.NPCType<VoidWormMinionHead>());
            if (index < 0 || index >= Main.maxNPCs)
                return;

            NPC brood = Main.npc[index];
            brood.ai[3] = NPC.whoAmI + 1;
            brood.scale = 0.66f;
            brood.netUpdate = true;
            NPC.ai[3] = spawned + 1;
            NPC.netUpdate = true;
        }

        private void FireScaleBurst(Player target, int phase)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            int count = 5 + phase * 2;
            float spread = MathHelper.ToRadians(48f + phase * 14f);
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(angle) * (11f + phase * 1.5f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<StarforgedScaleProjectile>(), 115 + phase * 15, 1f, Main.myPlayer);
            }
        }

        private void FireVoidOrbVolley(Player target, int phase)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            int count = phase == 1 ? 5 : 7;
            float spread = MathHelper.ToRadians(phase == 1 ? 70f : 88f);
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(angle) * (7.5f + phase);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<VoidWormOrbProjectile>(), 105 + phase * 15, 1f, Main.myPlayer);
            }
        }

        private void FireVoidLaserFan(Player target)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            float[] angles = { -0.16f, 0f, 0.16f };
            foreach (float angle in angles)
            {
                Vector2 velocity = aim.RotatedBy(angle) * 22f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<VoidWormLaserProjectile>(), 145, 1f, Main.myPlayer);
            }
        }

        public override void OnKill()
        {
            if (!IsBrood)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                for (int i = 0; i < 48; i++)
                {
                    Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 48f) * Main.rand.NextFloat(3f, 9f);
                    int dustIndex = Dust.NewDust(NPC.Center, 0, 0, DustID.PurpleTorch, velocity.X, velocity.Y, 80, new Color(172, 70, 255), 1.8f);
                    Main.dust[dustIndex].noGravity = true;
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active)
                    continue;

                if (npc.realLife == NPC.whoAmI && npc.whoAmI != NPC.whoAmI)
                    npc.active = false;
                if (!IsBrood && npc.type == ModContent.NPCType<VoidWormMinionHead>() && npc.ai[3] == NPC.whoAmI + 1)
                    npc.active = false;
            }

            if (!IsBrood)
            {
                GodsOnlyWorld.DownedStarforgedWorm = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
    }

    public class VoidWormHead : VoidWormHeadBase
    {
        protected override bool IsBrood => false;
        protected override int TotalSegments => 100;
        protected override int HeadLife => 125000;
        protected override float BodyScale => 1.15f;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidWormHead";

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidCore>()));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentNebula, 1, 18, 30));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WormTooth>(), 1, 8, 14));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), 1, 18, 28));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarforgedScale>(), 1, 35, 55));
        }
    }

    public class VoidWormMinionHead : VoidWormHeadBase
    {
        protected override bool IsBrood => true;
        protected override int TotalSegments => 20;
        protected override int HeadLife => 12500;
        protected override float BodyScale => 0.66f;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidWormMinionHead";
    }

    public class VoidWormBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidWormBody";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
        }

        public override void SetDefaults()
        {
            NPC.width = 58;
            NPC.height = 58;
            NPC.damage = 120;
            NPC.defense = 50;
            NPC.lifeMax = 125000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0f;
            NPC.netAlways = true;
        }

        public override void AI() => FollowSegment();

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.Y = ((int)NPC.ai[2] & 1) * frameHeight;
        }

        protected void FollowSegment()
        {
            int headIndex = (int)NPC.ai[1];
            int previousIndex = (int)NPC.ai[0];
            if (headIndex < 0 || headIndex >= Main.maxNPCs || previousIndex < 0 || previousIndex >= Main.maxNPCs)
            {
                NPC.active = false;
                return;
            }

            NPC head = Main.npc[headIndex];
            NPC previous = Main.npc[previousIndex];
            if (!head.active || !previous.active)
            {
                NPC.active = false;
                return;
            }

            NPC.timeLeft = 2;
            NPC.realLife = headIndex;
            NPC.lifeMax = head.lifeMax;
            NPC.life = head.life;
            bool brood = head.type == ModContent.NPCType<VoidWormMinionHead>();
            NPC.damage = brood ? 55 : 120;
            NPC.defense = brood ? 25 : 50;
            float spacing = System.Math.Max(12f, NPC.width * NPC.scale * 0.7f);
            Vector2 towardPrevious = previous.Center - NPC.Center;
            Vector2 direction = towardPrevious.SafeNormalize(Vector2.UnitY);
            NPC.Center = previous.Center - direction * spacing;
            NPC.velocity = previous.velocity;
            NPC.rotation = direction.ToRotation();
        }

        public override bool CheckDead()
        {
            int headIndex = (int)NPC.ai[1];
            return headIndex < 0 || headIndex >= Main.maxNPCs || !Main.npc[headIndex].active || Main.npc[headIndex].life <= 0;
        }
    }

    public class VoidWormTail : VoidWormBody
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidWormTail";
    }
}
