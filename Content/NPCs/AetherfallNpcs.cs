using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public class AetherfallScout : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismRiftDarter";

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = 90;
            NPC.defense = 45;
            NPC.lifeMax = 12000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(silver: 30);
            NPC.netAlways = true;
        }

        public override void AI()
        {
            if (!AetherfallEventSystem.Active)
            {
                NPC.active = false;
                return;
            }

            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.15f;
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 2;
            NPC.ai[0]++;
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            Vector2 destination = target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.025f) * 260f, -100f);
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * 10f;
            NPC.velocity = (NPC.velocity * 24f + desired) / 25f;
            NPC.rotation = NPC.velocity.ToRotation();

            if (NPC.ai[0] % 105f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim * 12f,
                    ModContent.ProjectileType<NullShardProjectile>(), 70, 1f, Main.myPlayer);
        }

        public override void OnKill() => AetherfallEventSystem.RegisterScoutKill();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentStardust, 1, 1, 3));
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.GodsOnlyMod.Bestiary.AetherfallScout"));
        }
    }

    public class AetherfallSentinel : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismShardMason";

        public override void SetDefaults()
        {
            NPC.width = 88;
            NPC.height = 88;
            NPC.damage = 150;
            NPC.defense = 100;
            NPC.lifeMax = 280000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.npcSlots = 5f;
            NPC.value = Item.buyPrice(gold: 30);
            NPC.netAlways = true;
        }

        public override void AI()
        {
            if (!AetherfallEventSystem.Active)
            {
                NPC.active = false;
                return;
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
            NPC.ai[0]++;
            float angle = NPC.ai[0] * 0.018f;
            Vector2 destination = target.Center + new Vector2((float)System.Math.Cos(angle) * 340f, (float)System.Math.Sin(angle) * 170f - 120f);
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * 9f;
            NPC.velocity = (NPC.velocity * 19f + desired) / 20f;
            NPC.rotation = NPC.velocity.X * 0.008f;

            if (NPC.ai[0] % 75f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FireFan(target, 5, NPC.life * 2 < NPC.lifeMax ? 15f : 11f);
        }

        public override void OnKill() => AetherfallEventSystem.RegisterSentinelKill();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 12, 18));
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.GodsOnlyMod.Bestiary.AetherfallSentinel"));
        }

        private void FireFan(Player target, int count, float speed)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            float spread = MathHelper.ToRadians(55f);
            for (int i = 0; i < count; i++)
            {
                float offset = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim.RotatedBy(offset) * speed,
                    ModContent.ProjectileType<NullShardProjectile>(), 95, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }
    }

    public class AetherfallSovereign : ModNPC
    {
        public override string Texture => "GodsOnlyMod/Content/NPCs/TheHollowSovereign";

        public override void SetDefaults()
        {
            NPC.width = 150;
            NPC.height = 150;
            NPC.damage = 230;
            NPC.defense = 150;
            NPC.lifeMax = 2600000;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.npcSlots = 12f;
            NPC.netAlways = true;
            NPC.value = Item.buyPrice(gold: 80);
            Music = MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/EndlessGod");
        }

        public override void AI()
        {
            if (!AetherfallEventSystem.Active)
            {
                NPC.active = false;
                return;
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
            NPC.ai[0]++;
            bool enraged = NPC.life * 2 < NPC.lifeMax;
            float speed = enraged ? 15f : 11f;
            float angle = NPC.ai[0] * (enraged ? 0.028f : 0.019f);
            Vector2 destination = target.Center + new Vector2((float)System.Math.Cos(angle) * 390f, -250f + (float)System.Math.Sin(angle * 0.8f) * 110f);
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * speed;
            NPC.velocity = (NPC.velocity * 16f + desired) / 17f;
            NPC.rotation = NPC.velocity.X * 0.006f;

            int cadence = enraged ? 42 : 62;
            if (NPC.ai[0] % cadence == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FirePattern(target, enraged ? 9 : 6, enraged ? 15f : 12f);

            if (enraged && NPC.ai[0] % 180f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FireRadial(12, 11f);
        }

        public override void OnKill() => AetherfallEventSystem.CompleteEvent();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AetherheartCharm>()));
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 25, 35));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentStardust, 1, 15, 25));
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.GodsOnlyMod.Bestiary.AetherfallSovereign"));
        }

        private void FirePattern(Player target, int count, float speed)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            float spread = MathHelper.ToRadians(70f);
            for (int i = 0; i < count; i++)
            {
                float offset = count == 1 ? 0f : MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim.RotatedBy(offset) * speed,
                    ModContent.ProjectileType<NullShardProjectile>(), 115, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }

        private void FireRadial(int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = (MathHelper.TwoPi * i / count + NPC.ai[0] * 0.015f).ToRotationVector2() * speed;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                    ModContent.ProjectileType<NullShardProjectile>(), 100, 1f, Main.myPlayer, i % 2 == 0 ? 1f : -1f);
            }
        }
    }
}
