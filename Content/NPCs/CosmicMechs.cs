using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public abstract class CosmicMech : ModNPC
    {
        protected abstract int MechIndex { get; }
        protected abstract string MechName { get; }
        protected abstract int MaximumLife { get; }
        protected abstract int ContactDamage { get; }
        protected abstract int Defense { get; }
        protected abstract Vector2 HoverOffset { get; }
        protected abstract int MainProjectile { get; }
        protected abstract Color ThemeColor { get; }
        protected virtual bool IsWorm => false;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = IsWorm ? 180 : 142;
            NPC.height = IsWorm ? 92 : 150;
            NPC.damage = ContactDamage;
            NPC.defense = Defense;
            NPC.lifeMax = MaximumLife;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.netAlways = true;
            NPC.value = Item.buyPrice(gold: 80);
            NPC.color = ThemeColor;
            Music = OptionalModMusic.GetTrack("Sounds/Music/EndlessGod");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            string lore = MechIndex switch
            {
                0 => "A red stellar sensor-core wrapped in an ancient weapons chassis. Its single eye tracks every movement.",
                1 => "A verdant targeting intelligence that grew beyond its original command limits.",
                2 => "A long, segmented siege engine that coils through the sky like a living constellation.",
                _ => "A six-cannon, four-bladed war machine concealing two forbidden weapon systems."
            };
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(lore));
        }

        public override void AI()
        {
            if (IsWorm && NPC.ai[1] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (!SpawnWormChain())
                {
                    NPC.active = false;
                    return;
                }
                NPC.ai[1] = 1f;
                NPC.netUpdate = true;
            }

            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.3f;
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 2;
            NPC.ai[0]++;
            float phase = NPC.life <= NPC.lifeMax / 3 ? 2f : NPC.life <= NPC.lifeMax * 2 / 3 ? 1f : 0f;
            float wave = (float)System.Math.Sin(NPC.ai[0] * (IsWorm ? 0.035f : 0.025f));
            Vector2 offset = HoverOffset;
            if (IsWorm)
                offset.Y += wave * 180f;
            else
                offset.Y += wave * 55f;
            offset.X += wave * (IsWorm ? 110f : 150f);
            Vector2 destination = target.Center + offset;
            float speed = (IsWorm ? 12f : 13f) + phase * 3f;
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.UnitY) * speed;
            NPC.velocity = (NPC.velocity * 24f + desired) / 25f;
            NPC.rotation = IsWorm ? NPC.velocity.ToRotation() : NPC.velocity.X * 0.004f;

            int cadence = (MechIndex == 3 ? 86 : IsWorm ? 78 : 74) - (int)phase * 12;
            if (NPC.ai[0] % cadence == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FirePattern(target, (int)phase);
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 7d)
            {
                NPC.frameCounter = 0d;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 12, 20));
            if (MechIndex == 0)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TomirisSigil>()));
            else if (MechIndex == 1)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ThumatozSigil>()));
            else if (MechIndex == 2)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TharizSigil>()));
            else
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.FragmentSolar, 1, 15, 25));
                npcLoot.Add(ItemDropRule.Common(ItemID.FragmentVortex, 1, 15, 25));
            }
        }

        public override void OnKill()
        {
            switch (MechIndex)
            {
                case 0: GodsOnlyWorld.DownedTumiriz = true; break;
                case 1: GodsOnlyWorld.DownedTomiris = true; break;
                case 2: GodsOnlyWorld.DownedThumatoz = true; break;
                case 3: GodsOnlyWorld.DownedThariz = true; break;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private bool SpawnWormChain()
        {
            const int totalSegments = 18;
            int freeSlots = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
                if (!Main.npc[i].active)
                    freeSlots++;
            if (freeSlots < totalSegments - 1)
                return false;

            int previousIndex = NPC.whoAmI;
            float spacing = 42f;
            for (int segment = 1; segment < totalSegments; segment++)
            {
                int type = segment == totalSegments - 1
                    ? ModContent.NPCType<Zx8ThumatozTail>()
                    : ModContent.NPCType<Zx8ThumatozBody>();
                int index = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type);
                if (index < 0 || index >= Main.maxNPCs)
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                        if (Main.npc[i].active && Main.npc[i].realLife == NPC.whoAmI && Main.npc[i].whoAmI != NPC.whoAmI)
                            Main.npc[i].active = false;
                    return false;
                }

                NPC body = Main.npc[index];
                body.Center = NPC.Center - NPC.velocity.SafeNormalize(Vector2.UnitY) * spacing * segment;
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

        private void FirePattern(Player target, int phase)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            int count = MechIndex == 3 ? 6 : (IsWorm ? 7 : 5) + phase * 2;
            float spread = MechIndex == 3 ? MathHelper.ToRadians(64f) : MathHelper.ToRadians(IsWorm ? 80f : 48f + phase * 16f);
            int damage = ContactDamage * 2 / 3 + phase * 12;

            if (MechIndex == 3)
            {
                int secretWeapon = (int)(NPC.ai[0] / 86f) % 4;
                if (secretWeapon == 1 || secretWeapon == 3)
                {
                    Vector2 charge = aim * (24f + phase * 3f);
                    NPC.velocity = charge;
                    NPC.netUpdate = true;
                    if (secretWeapon == 3)
                        FireRadial(8 + phase * 2, damage);
                    return;
                }
            }

            for (int i = 0; i < count; i++)
            {
                float angle = count == 1 ? 0f : MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(angle) * (MechIndex == 3 ? 15f : 12f + phase * 2f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                    MainProjectile, damage, 1f, Main.myPlayer);
            }

            if (MechIndex == 3 && phase == 2)
                FireRadial(12, damage);
        }

        private void FireRadial(int count, int damage)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count + NPC.ai[0] * 0.01f) * 10f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                    ProjectileID.DeathLaser, damage, 1f, Main.myPlayer);
            }
        }
    }

    [AutoloadBossHead]
    public sealed class Fr2Tumiriz : CosmicMech
    {
        protected override int MechIndex => 0;
        protected override string MechName => "Fr-2 Tumiriz";
        protected override int MaximumLife => 520000;
        protected override int ContactDamage => 170;
        protected override int Defense => 80;
        protected override Vector2 HoverOffset => new(0f, -250f);
        protected override int MainProjectile => ProjectileID.DeathLaser;
        protected override Color ThemeColor => new(255, 75, 90);
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Fr2Tumiriz";
        public override string BossHeadTexture => Texture + "_Head";
    }

    [AutoloadBossHead]
    public sealed class Ds6Tomiris : CosmicMech
    {
        protected override int MechIndex => 1;
        protected override string MechName => "Ds-6 Tomiris";
        protected override int MaximumLife => 620000;
        protected override int ContactDamage => 185;
        protected override int Defense => 95;
        protected override Vector2 HoverOffset => new(-300f, -100f);
        protected override int MainProjectile => ProjectileID.CursedFlameHostile;
        protected override Color ThemeColor => new(80, 235, 135);
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Ds6Tomiris";
        public override string BossHeadTexture => Texture + "_Head";
    }

    [AutoloadBossHead]
    public sealed class Zx8Thumatoz : CosmicMech
    {
        protected override int MechIndex => 2;
        protected override string MechName => "Zx-8 Thumatoz";
        protected override int MaximumLife => 780000;
        protected override int ContactDamage => 200;
        protected override int Defense => 105;
        protected override Vector2 HoverOffset => new(0f, -180f);
        protected override int MainProjectile => ProjectileID.MartianTurretBolt;
        protected override Color ThemeColor => new(115, 145, 255);
        protected override bool IsWorm => true;
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Zx8Thumatoz";
        public override string BossHeadTexture => Texture + "_Head";
    }

    [AutoloadBossHead]
    public sealed class Va7Thariz : CosmicMech
    {
        protected override int MechIndex => 3;
        protected override string MechName => "Va-7 Thariz";
        protected override int MaximumLife => 920000;
        protected override int ContactDamage => 220;
        protected override int Defense => 125;
        protected override Vector2 HoverOffset => new(0f, -210f);
        protected override int MainProjectile => ProjectileID.DeathLaser;
        protected override Color ThemeColor => new(235, 170, 80);
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Va7Thariz";
        public override string BossHeadTexture => Texture + "_Head";
    }

    public class Zx8ThumatozBody : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Zx8Thumatoz_Body";
        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 52;
            NPC.damage = 200;
            NPC.defense = 105;
            NPC.lifeMax = 780000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0f;
            NPC.netAlways = true;
        }

        public override void AI()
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
            Vector2 towardPrevious = previous.Center - NPC.Center;
            Vector2 direction = towardPrevious.SafeNormalize(Vector2.UnitY);
            NPC.Center = previous.Center - direction * NPC.width * 0.72f;
            NPC.velocity = previous.velocity;
            NPC.rotation = direction.ToRotation();
        }

        public override bool CheckDead()
        {
            int headIndex = (int)NPC.ai[1];
            return headIndex < 0 || headIndex >= Main.maxNPCs || !Main.npc[headIndex].active || Main.npc[headIndex].life <= 0;
        }
    }

    public sealed class Zx8ThumatozTail : Zx8ThumatozBody
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/CosmicMechs/Zx8Thumatoz_Tail";
    }
}
