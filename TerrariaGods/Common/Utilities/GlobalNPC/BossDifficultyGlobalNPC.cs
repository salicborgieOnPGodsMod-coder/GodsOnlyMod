using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Configs;
using GodsOnlyMod.TerrariaGods.Content.Items.Material;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Common.GlobalNPCs
{
    public class BossDifficultyGlobalNPC : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.boss;
        }

        public override void SetDefaults(NPC entity)
        {
            var config = TerrariaGodsConfig.Instance;
            if (config == null || (!config.ChaosDifficulty && !config.LegendaryDifficulty))
                return;

            float healthMultiplier = config.LegendaryDifficulty && config.ChaosBossHealthMultiplier < 2f
                ? 2f
                : config.ChaosBossHealthMultiplier;
            float damageMultiplier = config.LegendaryDifficulty && config.ChaosBossDamageMultiplier < 1.5f
                ? 1.5f
                : config.ChaosBossDamageMultiplier;
            entity.lifeMax = (int)(entity.lifeMax * healthMultiplier);
            entity.damage = (int)(entity.damage * damageMultiplier);
            entity.defense += 8;
        }

        public override void AI(NPC npc)
        {
            var config = TerrariaGodsConfig.Instance;
            if (config == null || (!config.ChaosDifficulty && !config.LegendaryDifficulty))
                return;

            // Chaos Mode Enrage below 50% HP
            if (npc.life < npc.lifeMax * 0.5f)
            {
                if (npc.ModNPC != null && npc.ModNPC.Mod == Mod)
                    npc.position += npc.velocity * 0.16f;

                if (config.ChaosEnrageProjectiles && npc.type == NPCID.Plantera && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    npc.localAI[3]++;
                    if (npc.localAI[3] >= 180f)
                    {
                        npc.localAI[3] = 0f;
                        for (int i = 0; i < 8; i++)
                        {
                            Vector2 velocity = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 8f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, velocity, ProjectileID.DeathLaser, npc.damage / 5, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                }

                bool chaosAttacksEnabled = npc.ModNPC != null
                    ? npc.ModNPC.Mod == Mod
                    : config.ChaosVanillaBossAttacks;
                if (config.ChaosEnrageProjectiles && chaosAttacksEnabled && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    // Aimed fireball every 120 ticks
                    if (Main.GameUpdateCount % 120 == 0)
                    {
                        Player target = Main.player[npc.target];
                        if (target.active && !target.dead)
                        {
                            Vector2 shootVel = npc.DirectionTo(target.Center) * 11f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, shootVel, ProjectileID.CultistBossFireBall, npc.damage / 4, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }

                    // 6-way Chaos radial ring every 300 ticks (5 seconds)
                    if (Main.GameUpdateCount % 300 == 0)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 ringVel = (MathHelper.TwoPi / 6f * i).ToRotationVector2() * 7.5f;
#pragma warning disable IDE0058 // Expression value is never used
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, ringVel, ProjectileID.GreekFire1, npc.damage / 5, 1f, Main.myPlayer);
#pragma warning restore IDE0058 // Expression value is never used
                        }
                    }
                }
            }
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.type != NPCID.Plantera)
                return true;

            Texture2D texture = ModContent.Request<Texture2D>("GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/PlanteraBlue").Value;
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(texture, npc.Center - screenPos, null, npc.GetAlpha(drawColor), npc.rotation, texture.Size() * 0.5f, npc.scale, effects, 0f);
            return false;
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var config = TerrariaGodsConfig.Instance;
            if (config == null || (!config.ChaosDifficulty && !config.LegendaryDifficulty))
                return;

            bool isTerrariaGodsBoss = npc.ModNPC != null && npc.ModNPC.Mod == Mod;
            bool isVanillaRewardBoss = npc.type == NPCID.WallofFlesh || npc.type == NPCID.Plantera || npc.type == NPCID.Golem;
            if (!isTerrariaGodsBoss && !isVanillaRewardBoss)
                return;

            // Chaos rewards are limited to this mod's bosses and its supported vanilla progression bosses.
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 18));
#pragma warning restore IDE0058 // Expression value is never used

            if (npc.type == NPCID.WallofFlesh)
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSoulCore>(), 3));
#pragma warning restore IDE0058 // Expression value is never used
            else if (npc.type == NPCID.Plantera)
            {
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 3));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OvergrowthPetals>(), 1, 5, 10));
#pragma warning restore IDE0058 // Expression value is never used
            }
            else if (npc.type == NPCID.Golem)
#pragma warning disable IDE0058 // Expression value is never used
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalInfernoStaff>(), 3));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }
}
