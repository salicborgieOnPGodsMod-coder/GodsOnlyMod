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
    public class Yharon : ModNPC
    {
        public const string FullBodySheetPath = "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/YharonDragonFullBody";
        public const string BossHeadIconPath = "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/YharonBossHead";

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
            NPC.width = 192;
            NPC.height = 160;
            NPC.damage = 180;
            NPC.defense = 90;
            NPC.lifeMax = 450000;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(platinum: 2);
            NPC.boss = true;
            NPC.npcSlots = 10f;

            // CRITICAL: Custom AI (-1) prevents vanilla Betsy/Fishron AI from spawning extra clones
            NPC.aiStyle = -1;
            NPC.color = new Color(255, 110, 40); // Fiery Orange-Red Yaron tint
        }

        public override void AI()
        {
            // Safety guard: only the server should despawn an accidentally duplicated boss.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC other = Main.npc[i];
                    if (other.active && other.whoAmI < NPC.whoAmI && (other.type == Type || other.type == ModContent.NPCType<Yharon>()))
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
                NPC.velocity.Y -= 0.4f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.spriteDirection = NPC.direction = (target.Center.X > NPC.Center.X) ? 1 : -1;

            ref float timer = ref NPC.ai[0];
            ref float state = ref NPC.ai[1];
            timer++;

            if (state == 0f) // Hover & Fireball Barrage
            {
                Vector2 hoverPos = target.Center + new Vector2(-NPC.direction * 420f, -180f);
                Vector2 toHover = hoverPos - NPC.Center;
                NPC.velocity = Vector2.Lerp(NPC.velocity, toHover * 0.08f, 0.1f);

                if (timer % 35 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 shootVel = NPC.DirectionTo(target.Center) * 14f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, shootVel, ModContent.ProjectileType<YharonBlazingOrb>(), 65, 2f, Main.myPlayer);
                    SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
                }

                if (timer >= 160 && timer < 180)
                {
                    NPC.velocity *= 0.94f;
                }

                if (timer >= 180)
                {
                    timer = 0;
                    state = 1f;
                    NPC.velocity = NPC.DirectionTo(target.Center) * 24f;
                    NPC.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
            }
            else if (state == 1f) // High-Speed Dragon Dash
            {
                NPC.velocity *= 0.985f;
                if (timer >= 65)
                {
                    timer = 0;
                    state = 0f;
                }
            }
        }

        public override void OnKill()
        {
            DownedBossSystem.downedYharonBlazingDragon = true;
            AuricOreSpawnSystem.SpawnAuricTeslaOre();
        }

        public override void FindFrame(int frameHeight)
        {
            int frame;
            if (NPC.ai[1] == 1f)
                frame = NPC.ai[0] < 25f ? 4 : 5;
            else if (NPC.ai[0] >= 160f)
                frame = 3;
            else if (NPC.ai[0] % 70f >= 35f)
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

    public class YharonBlazingOrb : ModProjectile
    {
        public override string Texture => ModContent.HasAsset("GodsOnlyMod/TerrariaGods/Content/Projectiles/YharonBlazingOrb")
            ? "GodsOnlyMod/TerrariaGods/Content/Projectiles/YharonBlazingOrb"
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

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, -Projectile.velocity.X * 0.08f, -Projectile.velocity.Y * 0.08f, 100, default, 1.2f);
                dust.noGravity = true;
            }
        }
    }
}
