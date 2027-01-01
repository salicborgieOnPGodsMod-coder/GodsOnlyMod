using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class Yaron : ModNPC
    {
        public const string FullBodySheetPath = "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/YaronDragonFullBody";
        public const string BossHeadIconPath = "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/YaronBossHead";

        public override string Texture => ModContent.HasAsset(FullBodySheetPath)
            ? FullBodySheetPath
            : $"Terraria/Images/NPC_{NPCID.DD2Betsy}";
        public override string BossHeadTexture => ModContent.HasAsset(BossHeadIconPath)
            ? BossHeadIconPath
            : $"Terraria/Images/NPC_Head_Boss_{NPCID.Sets.BossHeadTextures[NPCID.DD2Betsy]}";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 216;
            NPC.height = 180;
            NPC.damage = 220;
            NPC.defense = 115;
            NPC.lifeMax = 260000;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(platinum: 5);
            NPC.boss = true;
            NPC.npcSlots = 10f;
            NPC.scale = 1.15f;

            // Custom AI prevents cloning on top
            NPC.aiStyle = -1;
            NPC.color = new Color(255, 200, 50); // Golden Jungle Dragon Yharon tint
        }

        public override void AI()
        {
            // Single-dragon duplicate guard; only the server should remove duplicates.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC other = Main.npc[i];
                    if (other.active && other.whoAmI < NPC.whoAmI && (other.type == Type || other.type == ModContent.NPCType<Yaron>()))
                    {
                        NPC.active = false;
                        return;
                    }
                }
            }

            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];

            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.spriteDirection = NPC.direction = (target.Center.X > NPC.Center.X) ? 1 : -1;

            ref float timer = ref NPC.ai[0];
            ref float state = ref NPC.ai[1];
            timer++;

            if (state == 0f) // Rapid Flame Breath & Homing Orbs
            {
                Vector2 hoverPos = target.Center + new Vector2(-NPC.direction * 380f, -150f);
                NPC.velocity = Vector2.Lerp(NPC.velocity, (hoverPos - NPC.Center) * 0.1f, 0.12f);

                if (timer % 20 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 shootVel = NPC.DirectionTo(target.Center).RotatedByRandom(0.15f) * 16f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, shootVel, ModContent.ProjectileType<YaronPrismaticFlame>(), 90, 2f, Main.myPlayer);
                }

                if (timer >= 120 && timer < 140)
                {
                    NPC.velocity *= 0.94f;
                }

                if (timer >= 140)
                {
                    timer = 0;
                    state = 1f;
                    NPC.velocity = NPC.DirectionTo(target.Center) * 30f;
                    NPC.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
            }
            else if (state == 1f) // Double Phase-2 Dash
            {
                NPC.velocity *= 0.98f;
                if (timer >= 24 && timer < 40)
                {
                    NPC.velocity *= 0.90f;
                }
                if (timer == 40)
                {
                    NPC.velocity = NPC.DirectionTo(target.Center) * 32f;
                    NPC.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
                if (timer >= 85)
                {
                    timer = 0;
                    state = 0f;
                }
            }
        }

        public override void OnKill() => DownedBossSystem.downedYaron = true;

        public override void FindFrame(int frameHeight)
        {
            int frame;
            if (NPC.ai[1] == 1f)
            {
                if (NPC.ai[0] < 24f) frame = 3;
                else if (NPC.ai[0] < 40f) frame = 4;
                else frame = 5;
            }
            else if (NPC.ai[0] >= 120f)
                frame = 3;
            else if (NPC.ai[0] % 40f >= 20f)
                frame = 2;
            else if (NPC.ai[0] % 20f >= 10f)
                frame = 1;
            else
                frame = 0;

            NPC.frameCounter = frame;
            NPC.frame.Y = frame * frameHeight;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = NPC.frame.Size() / 2f;
            Vector2 screenCenter = NPC.Center - screenPos;

            spriteBatch.Draw(tex, screenCenter, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
            return false;
        }
    }

    public class YaronPrismaticFlame : ModProjectile
    {
        public override string Texture => ModContent.HasAsset("GodsOnlyMod/TerrariaGods/Content/Projectiles/YaronPrismaticFlame")
            ? "GodsOnlyMod/TerrariaGods/Content/Projectiles/YaronPrismaticFlame"
            : "Terraria/Images/Projectile_" + ProjectileID.DD2BetsyFireball;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();

            int targetIndex = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
            if (targetIndex >= 0)
            {
                Player target = Main.player[targetIndex];
                if (target.active && !target.dead)
                {
                    Vector2 desired = Projectile.DirectionTo(target.Center) * 12f;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
                }
            }

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, -Projectile.velocity.X * 0.08f, -Projectile.velocity.Y * 0.08f, 100, new Color(255, 205, 75), 1.15f);
                dust.noGravity = true;
            }
        }
    }
}
