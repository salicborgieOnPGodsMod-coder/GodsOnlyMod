using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public class RedlineTitan : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/TheHollowSovereign";

        public override void SetDefaults()
        {
            NPC.width = 148;
            NPC.height = 148;
            NPC.damage = 190;
            NPC.defense = 135;
            NPC.lifeMax = 3000000;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 100);
            NPC.npcSlots = 12f;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.2f;
                NPC.timeLeft = 10;
                return;
            }

            NPC.ai[3]++;
            if (NPC.ai[3] <= 180f)
            {
                NPC.velocity *= 0.94f;
                if (NPC.ai[3] == 1f)
                {
                    NPC.netUpdate = true;
                    if (Main.netMode != NetmodeID.Server)
                        Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.RedlineTitan"), new Color(220, 45, 50));
                }
                return;
            }

            if (NPC.ai[2] == 0f && NPC.life <= NPC.lifeMax / 2)
            {
                NPC.ai[2] = 1f;
                NPC.damage = 245;
                NPC.defense = 155;
                NPC.netUpdate = true;
                if (Main.netMode != NetmodeID.Server)
                    PlayPhaseChangeEffect();
            }

            bool secondPhase = NPC.ai[2] > 0f;
            NPC.ai[1]++;
            int state = (int)NPC.ai[0];
            float speed = secondPhase ? 18f : 12f;

            if (state == 0)
            {
                MoveToward(target.Center + new Vector2(target.direction * -300f, -250f), speed, secondPhase ? 0.13f : 0.09f);
                if (NPC.ai[1] == (secondPhase ? 38f : 50f))
                    FireFan(target, secondPhase ? 9 : 5, secondPhase ? 165 : 125);
            }
            else if (state == 1)
            {
                if (NPC.ai[1] < 36f)
                    MoveToward(target.Center + new Vector2(0f, -310f), speed * 0.65f, 0.12f);
                else if (NPC.ai[1] == 36f)
                {
                    NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (secondPhase ? 30f : 23f);
                    NPC.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
                }
                else
                    NPC.velocity *= 0.985f;
            }
            else
            {
                float angle = Main.GameUpdateCount * (secondPhase ? 0.035f : 0.022f);
                Vector2 orbit = target.Center + new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * 340f;
                MoveToward(orbit, speed, 0.1f);
                int interval = secondPhase ? 42 : 62;
                if (NPC.ai[1] > 20f && (int)NPC.ai[1] % interval == 0)
                    FireRadial(secondPhase ? 14 : 9, secondPhase ? 145 : 110);
            }

            if (NPC.ai[1] >= 112f)
            {
                NPC.ai[0] = (NPC.ai[0] + 1f) % 3f;
                NPC.ai[1] = 0f;
                NPC.netUpdate = true;
            }
        }

        private void MoveToward(Vector2 destination, float maxSpeed, float inertia)
        {
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * maxSpeed;
            NPC.velocity = NPC.velocity * (1f - inertia) + desired * inertia;
            NPC.rotation = NPC.velocity.X * 0.012f;
        }

        private void FireFan(Player target, int count, int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            float spread = MathHelper.ToRadians(count == 5 ? 46f : 64f);
            for (int i = 0; i < count; i++)
            {
                float offset = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(offset) * 13f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<NullShardProjectile>(), damage, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }

        private void FireRadial(int count, int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count + Main.GameUpdateCount * 0.012f;
                Vector2 velocity = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * 10f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<NullShardProjectile>(), damage, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }

        private void PlayPhaseChangeEffect()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.Center);
            for (int i = 0; i < 80; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(10f, 10f);
                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.RedTorch);
                Main.dust[dust].velocity = velocity;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].scale = Main.rand.NextFloat(1.3f, 2.4f);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 center = NPC.Center - screenPos;
            bool secondPhase = NPC.ai[2] > 0f;
            float pulse = 1f + (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f) * 0.06f;
            Color metal = secondPhase ? new Color(160, 170, 182) : new Color(90, 100, 112);
            Color darkMetal = new Color(24, 28, 36);
            Color edge = new Color(205, 210, 216);

            DrawPlate(spriteBatch, pixel, center, 72f, 92f, NPC.rotation, darkMetal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(0f, -10f).RotatedBy(NPC.rotation), 46f, 78f, NPC.rotation, metal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(-40f, -5f).RotatedBy(NPC.rotation), 28f, 78f, NPC.rotation - 0.48f, darkMetal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(40f, -5f).RotatedBy(NPC.rotation), 28f, 78f, NPC.rotation + 0.48f, darkMetal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(-48f, -30f).RotatedBy(NPC.rotation), 52f, 15f, NPC.rotation - 0.72f, edge);
            DrawPlate(spriteBatch, pixel, center + new Vector2(48f, -30f).RotatedBy(NPC.rotation), 52f, 15f, NPC.rotation + 0.72f, edge);
            DrawPlate(spriteBatch, pixel, center + new Vector2(-22f, 49f).RotatedBy(NPC.rotation), 20f, 54f, NPC.rotation - 0.18f, metal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(22f, 49f).RotatedBy(NPC.rotation), 20f, 54f, NPC.rotation + 0.18f, metal);
            DrawPlate(spriteBatch, pixel, center + new Vector2(0f, -16f).RotatedBy(NPC.rotation), 26f, 26f, NPC.rotation, new Color(255, 35, 40) * pulse);
            DrawPlate(spriteBatch, pixel, center + new Vector2(0f, -16f).RotatedBy(NPC.rotation), 8f, 35f, NPC.rotation + MathHelper.PiOver2, Color.White);

            if (NPC.ai[3] <= 180f)
            {
                float reveal = NPC.ai[3] / 180f;
                for (int i = 0; i < 8; i++)
                {
                    float angle = MathHelper.TwoPi * i / 8f + Main.GlobalTimeWrappedHourly;
                    Vector2 shard = center + new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * (90f + reveal * 35f);
                    DrawPlate(spriteBatch, pixel, shard, 5f, 26f, angle + MathHelper.PiOver2, edge * (1f - reveal * 0.35f));
                }
            }

            return false;
        }

        private static void DrawPlate(SpriteBatch spriteBatch, Texture2D pixel, Vector2 center, float width, float height, float rotation, Color color)
        {
            spriteBatch.Draw(pixel, center, null, color, rotation, new Vector2(0.5f), new Vector2(width, height), SpriteEffects.None, 0f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetheriumBar>(), 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 30, 45));
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            GodsOnlyWorld.DownedRedlineTitan = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
