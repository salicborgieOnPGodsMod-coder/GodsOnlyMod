using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework.Graphics;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Items.Materials;
using GodsOnlyMod.TerrariaGods.Content.Items.Weapons;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses.CosmicMechs
{
    [AutoloadBossHead]
    public class CosmicAres : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicAres";

        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicAres_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 160;
            NPC.height = 180;
            NPC.damage = 225;
            NPC.defense = 95;
            NPC.lifeMax = 900000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 5);
            NPC.color = new Color(180, 120, 255);

            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/CosmicApocalypseTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("The central war-chassis of the Cosmic Mechs, commanding Artemis and Apollo in synchronized orbital annihilation.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(0f, -310f), 16f, 16f);

            if (NPC.ai[0] % 70 == 0)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.MartianTurretBolt, 6, 40f, 16f, 75);

            if (NPC.ai[0] % 210 == 0)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.DeathLaser, 14, 12f, 72, 0f);
        }

        public override void FindFrame(int frameHeight) => CosmicMechSprite.Animate(NPC, frameHeight);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            CosmicMechSprite.Draw(NPC, spriteBatch, screenPos, drawColor, Texture,
                "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicAres_Glow", new Vector3(0.20f, 0.12f, 0.42f));

        public override void OnKill()
        {
            DownedBossSystem.downedCosmicAres = true;
            DownedBossSystem.UpdateCosmicMechProgress();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 70, 110));
#pragma warning restore IDE0058 // Expression value is never used
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 2));
#pragma warning restore IDE0058 // Expression value is never used
        }
    }

    [AutoloadBossHead]
    public class CosmicArtemis : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicArtemis";

        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicArtemis_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 130;
            NPC.height = 142;
            NPC.damage = 200;
            NPC.defense = 80;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(255, 130, 60);
        }

        public override void FindFrame(int frameHeight) => CosmicMechSprite.Animate(NPC, frameHeight);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            CosmicMechSprite.Draw(NPC, spriteBatch, screenPos, drawColor, Texture,
                "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicArtemis_Glow", new Vector3(0.40f, 0.08f, 0.28f));

        public override void OnKill()
        {
            DownedBossSystem.downedCosmicArtemis = true;
            DownedBossSystem.UpdateCosmicMechProgress();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 45, 65));
#pragma warning restore IDE0058 // Expression value is never used
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(-380f, -120f), 19f, 14f);
            NPC.rotation = NPC.DirectionTo(player.Center).ToRotation() - MathHelper.PiOver2;

            if (NPC.ai[0] % 55 == 0)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.DeathLaser, 3, 18f, 18f, 70);
        }
    }

    [AutoloadBossHead]
    public class CosmicApollo : ModNPC
    {
        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicApollo";

        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicApollo_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 130;
            NPC.height = 142;
            NPC.damage = 205;
            NPC.defense = 80;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(110, 255, 160);
        }

        public override void FindFrame(int frameHeight) => CosmicMechSprite.Animate(NPC, frameHeight);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            CosmicMechSprite.Draw(NPC, spriteBatch, screenPos, drawColor, Texture,
                "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/CosmicMechsPNGs/CosmicApollo_Glow", new Vector3(0.05f, 0.30f, 0.34f));

        public override void OnKill()
        {
            DownedBossSystem.downedCosmicApollo = true;
            DownedBossSystem.UpdateCosmicMechProgress();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
#pragma warning disable IDE0058 // Expression value is never used
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 45, 65));
#pragma warning restore IDE0058 // Expression value is never used
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            NPC.rotation = NPC.DirectionTo(player.Center).ToRotation() - MathHelper.PiOver2;

            if (NPC.ai[1] == 0f)
            {
                BossAIHelper.HoverTo(NPC, player.Center + new Vector2(380f, -120f), 19f, 14f);

                if (NPC.ai[0] % 65 == 0)
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.CursedFlameHostile, 3, 22f, 16f, 72);

                if (NPC.ai[0] >= 190f)
                {
                    NPC.ai[0] = 0f;
                    NPC.ai[1] = 1f;
                    BossAIHelper.DashAt(NPC, player.Center, 26f);
                }
            }
            else if (NPC.ai[0] >= 32f)
            {
                NPC.ai[0] = 0f;
                NPC.ai[1] = 0f;
                NPC.netUpdate = true;
            }
        }
    }

    internal static class CosmicMechSprite
    {
        public static void Animate(NPC npc, int frameHeight)
        {
            npc.frameCounter++;
            if (npc.frameCounter >= 7d)
            {
                npc.frameCounter = 0d;
                npc.frame.Y += frameHeight;
                if (npc.frame.Y >= frameHeight * 6)
                    npc.frame.Y = 0;
            }
        }

        public static bool Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, string texturePath, string glowPath, Vector3 lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(texturePath).Value;
            Texture2D glow = ModContent.Request<Texture2D>(glowPath).Value;
            Vector2 position = npc.Center - screenPos;
            Vector2 origin = new Vector2(npc.frame.Width, npc.frame.Height) * 0.5f;
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(texture, position, npc.frame, npc.GetAlpha(drawColor), npc.rotation, origin, npc.scale, effects, 0f);
            spriteBatch.Draw(glow, position, npc.frame, Color.White * npc.Opacity, npc.rotation, origin, npc.scale, effects, 0f);
            Lighting.AddLight(npc.Center, lightColor.X, lightColor.Y, lightColor.Z);
            return false;
        }
    }
}
