using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Content.Items.Accessory;
using GodsOnlyMod.TerrariaGods.Content.Items;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class AetherfallSovereign : ModNPC
    {
        private const int PatternLength = 150;

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralgelionSlime";
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/AstralgelionSlime_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 132;
            NPC.height = 104;
            NPC.damage = 180;
            NPC.defense = 90;
            NPC.lifeMax = 1100000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.color = new Color(171, 110, 255);
            Music = MusicLoader.GetMusicSlot("GodsOnlyMod/Sounds/Music/InfinityRealmTheme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.GodsOnlyMod.TerrariaGods.Bestiary.AetherfallSovereign")));

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.5f;
                if (NPC.timeLeft > 60)
                    NPC.timeLeft = 60;
                return;
            }

            int phase = NPC.life > NPC.lifeMax * 0.66f ? 0 : NPC.life > NPC.lifeMax * 0.33f ? 1 : 2;
            if ((int)NPC.ai[2] != phase)
            {
                NPC.ai[2] = phase;
                NPC.ai[0] = 0f;
                NPC.netUpdate = true;
            }

            NPC.ai[0]++;
            int pattern = (int)NPC.ai[1];
            if (NPC.ai[0] >= PatternLength)
            {
                NPC.ai[0] = 0f;
                NPC.ai[1] = (pattern + 1 + phase) % 3;
                pattern = (int)NPC.ai[1];
                NPC.netUpdate = true;
            }

            float orbitAngle = Main.GameUpdateCount * (phase == 2 ? 0.04f : 0.027f);
            Vector2 orbit = new Vector2((float)System.Math.Sin(orbitAngle) * (pattern == 0 ? 260f : 190f), -190f + (float)System.Math.Cos(orbitAngle * 0.7f) * 80f);
            Vector2 destination = target.Center + orbit;
            float moveSpeed = pattern == 2 ? 22f : phase == 2 ? 19f : 15f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(destination) * moveSpeed, pattern == 2 ? 0.12f : 0.07f);
            NPC.rotation = NPC.velocity.X * 0.012f;

            int timer = (int)NPC.ai[0];
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attackDamage = phase == 2 ? 62 : phase == 1 ? 52 : 42;
            if (pattern == 0 && timer % 45 == 1)
                FireRing(ProjectileID.ShadowBeamHostile, phase == 2 ? 16 : 12, 7f + phase, attackDamage, timer * 0.03f);
            else if (pattern == 1 && timer % 50 == 1)
                FireFan(target, phase == 2 ? 7 : 5, phase == 2 ? 42f : 50f, 9f + phase, attackDamage);
            else if (pattern == 2 && (timer == 1 || timer == 75))
                DashBurst(target, phase, attackDamage);
        }

        private void FireRing(int projectileType, int count, float speed, int damage, float rotation)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Vector2.UnitY.RotatedBy(MathHelper.TwoPi * i / count + rotation) * speed;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, damage, 1f, Main.myPlayer);
            }
        }

        private void FireFan(Player target, int count, float spreadDegrees, float speed, int damage)
        {
            Vector2 aim = NPC.DirectionTo(target.Center);
            for (int i = 0; i < count; i++)
            {
                float offset = MathHelper.ToRadians(-spreadDegrees * 0.5f + spreadDegrees * i / (count - 1f));
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim.RotatedBy(offset) * speed, ProjectileID.ShadowBeamHostile, damage, 1f, Main.myPlayer);
            }
        }

        private void DashBurst(Player target, int phase, int damage)
        {
            Vector2 aim = NPC.DirectionTo(target.Center);
            NPC.velocity = aim * (phase == 2 ? 26f : 21f);
            NPC.netUpdate = true;
            FireRing(ProjectileID.ShadowBeamHostile, phase == 2 ? 10 : 8, 6f, damage, Main.GameUpdateCount * 0.05f);
        }

        public override void OnKill() => AetherfallSystem.CompleteEvent();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherfallMantle>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherglassBlockItem>(), 1, 40, 60));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherglassWallItem>(), 1, 30, 50));
        }
    }
}
