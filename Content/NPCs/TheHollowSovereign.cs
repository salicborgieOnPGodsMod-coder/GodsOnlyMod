using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader.Utilities;
using Terraria.Audio;
using GodsOnlyMod.Core;
using GodsOnlyMod.Content.Projectiles;

namespace GodsOnlyMod.Content.NPCs
{
    public class TheHollowSovereign : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/TheHollowSovereign";

        public override void SetDefaults()
        {
            Music = MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/EndlessGod");
            NPC.width = 160;
            NPC.height = 160;
            NPC.damage = 140;
            NPC.defense = 85;
            NPC.lifeMax = 1100000;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.npcSlots = 10f;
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

            if (NPC.ai[2] == 0f && NPC.life <= 823900)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.ai[2] = 1f;
                    NPC.lifeMax = 1800000;
                    NPC.life = NPC.lifeMax;
                    NPC.damage = 180;
                    NPC.defense = 125;
                    NPC.ai[0] = 0f;
                    NPC.ai[1] = 0f;
                    NPC.velocity = Vector2.Zero;
                    NPC.netUpdate = true;
                }

            }

            bool trueForm = NPC.ai[2] > 0f;
            if (trueForm)
            {
                if (NPC.localAI[0] == 0f)
                {
                    PlayTransformationEffect();
                    NPC.localAI[0] = 1f;
                }

                NPC.lifeMax = 1800000;
                NPC.damage = 180;
                NPC.defense = 125;
            }

            NPC.ai[1]++;
            float speed = trueForm ? 0.17f : 0.08f;
            int attackInterval = trueForm ? 48 : 96;
            int state = (int)NPC.ai[0];

            if (state == 0)
            {
                Vector2 hoverPosition = target.Center + new Vector2(target.direction * -320f, -250f);
                MoveToward(hoverPosition, trueForm ? 17f : 10f, speed);

                if (NPC.ai[1] == 54f)
                    FireFan(target, trueForm ? 11 : 5, trueForm);
            }
            else if (state == 1)
            {
                if (NPC.ai[1] < 30f)
                {
                    MoveToward(target.Center + new Vector2(0f, -300f), 8f, 0.1f);
                }
                else if (NPC.ai[1] == 30f)
                {
                    Vector2 dashVelocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (trueForm ? 28f : 20f);
                    NPC.velocity = dashVelocity * (trueForm ? 1.4f : 1f);
                    NPC.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
                }
            }
            else
            {
                float orbitAngle = Main.GameUpdateCount * (trueForm ? 0.05f : 0.025f);
                Vector2 orbitPosition = target.Center + new Vector2((float)System.Math.Cos(orbitAngle), (float)System.Math.Sin(orbitAngle)) * 360f;
                MoveToward(orbitPosition, trueForm ? 20f : 12f, speed);

                if (NPC.ai[1] > 15f && (int)NPC.ai[1] % attackInterval == 0)
                    FireRadial(trueForm ? 16 : 8, trueForm);
            }

            if (NPC.ai[1] >= 110f)
            {
                NPC.ai[0] = (NPC.ai[0] + 1f) % 3f;
                NPC.ai[1] = 0f;
                NPC.netUpdate = true;
            }
        }

        private void PlayTransformationEffect()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath14, NPC.Center);
            for (int i = 0; i < 90; i++)
            {
                float angle = MathHelper.TwoPi * i / 90f;
                Vector2 velocity = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * Main.rand.NextFloat(3f, 11f);
                int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.WhiteTorch);
                Main.dust[dustIndex].velocity = velocity;
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].scale = Main.rand.NextFloat(1.2f, 2.4f);
            }
        }

        private void MoveToward(Vector2 destination, float maxSpeed, float inertia)
        {
            Vector2 desiredVelocity = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * maxSpeed;
            NPC.velocity = (NPC.velocity * (1f - inertia)) + (desiredVelocity * inertia);
            NPC.rotation = NPC.velocity.X * 0.015f;
        }

        private void FireFan(Player target, int count, bool trueForm)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            float spread = MathHelper.ToRadians(count == 5 ? 46f : 60f);
            for (int i = 0; i < count; i++)
            {
                float offset = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(offset) * 12f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<NullShardProjectile>(), trueForm ? 145 : 95, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }

        private void FireRadial(int count, bool trueForm)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count + (trueForm ? Main.GameUpdateCount * 0.035f : 0f);
                Vector2 velocity = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * (trueForm ? 11f : 9f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<NullShardProjectile>(), trueForm ? 125 : 85, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool trueForm = NPC.ai[2] > 0f;
            string texturePath = trueForm ? "GodsOnlyMod/Content/NPCs/VoidEmperor" : Texture;
            Texture2D texture = ModContent.Request<Texture2D>(texturePath).Value;
            Vector2 origin = texture.Size() * 0.5f;
            Vector2 drawPosition = NPC.Center - screenPos;
            DrawSwirlingAura(spriteBatch, drawPosition, trueForm);
            float pulse = 1f + (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * (trueForm ? 6f : 3f)) * 0.025f;
            float scale = trueForm ? 0.68f : 0.60f;
            Main.EntitySpriteDraw(texture, drawPosition, null, Color.White * 0.3f, NPC.rotation, origin, scale * 1.08f * pulse, SpriteEffects.None);
            Main.EntitySpriteDraw(texture, drawPosition, null, Color.White, NPC.rotation, origin, scale * pulse, SpriteEffects.None);
            return false;
        }

        private static void DrawSwirlingAura(SpriteBatch spriteBatch, Vector2 center, bool trueForm)
        {
            float time = Main.GlobalTimeWrappedHourly;
            int rings = trueForm ? 4 : 2;
            int segments = 48;
            for (int ring = 0; ring < rings; ring++)
            {
                float baseRadius = 118f + ring * 22f;
                float rotation = time * (trueForm ? 1.7f : 0.8f) * (ring % 2 == 0 ? 1f : -1f);
                for (int segment = 0; segment < segments; segment++)
                {
                    if ((segment + ring * 5) % 7 == 0)
                        continue;

                    float angle1 = MathHelper.TwoPi * segment / segments + rotation;
                    float angle2 = MathHelper.TwoPi * (segment + 1) / segments + rotation;
                    float wave1 = (float)System.Math.Sin(angle1 * 3f + time * 2f) * 13f;
                    float wave2 = (float)System.Math.Sin(angle2 * 3f + time * 2f) * 13f;
                    Vector2 start = center + new Vector2((float)System.Math.Cos(angle1) * (baseRadius + wave1), (float)System.Math.Sin(angle1) * (baseRadius * 0.72f + wave1));
                    Vector2 end = center + new Vector2((float)System.Math.Cos(angle2) * (baseRadius + wave2), (float)System.Math.Sin(angle2) * (baseRadius * 0.72f + wave2));
                    Vector2 delta = end - start;
                    Color color = (segment + ring) % 2 == 0 ? Color.White : new Color(170, 170, 170);
                    spriteBatch.Draw(TextureAssets.MagicPixel.Value, start, null, color * (trueForm ? 0.9f : 0.65f), delta.ToRotation(), new Vector2(0f, 0.5f), new Vector2(delta.Length(), trueForm ? 2f : 1.5f), SpriteEffects.None, 0f);
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 30, 20, 35));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentSolar, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentNebula, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentVortex, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentStardust, 1, 25, 40));
        }

        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            GodsOnlyWorld.DownedHollowSovereign = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
