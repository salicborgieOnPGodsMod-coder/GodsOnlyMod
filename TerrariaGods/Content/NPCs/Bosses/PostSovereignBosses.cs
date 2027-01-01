using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    public abstract class PostSovereignBoss : ModNPC
    {
        protected abstract string AssetName { get; }
        protected abstract string Lore { get; }
        protected abstract int Life { get; }
        protected abstract int Damage { get; }
        protected abstract int Defense { get; }
        protected abstract Color ThemeColor { get; }
        protected abstract void RunPhase(Player target, int phase, int timer, bool enraged);
        protected abstract void MarkDefeated();

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/" + (AssetName switch
        {
            "TheTrueVoid" => "CosmosSovereign",
            "CosmicChampion" => "CosmicThanatos",
            "TheCosmicVoid" => "CosmosSlime",
            "TrueCosmosVoid" => "CosmicThanatos",
            "EricPrimordialLeviathan" => "AstralDeusHead",
            "CosmosChampionOfVoid" => "CosmosSovereign",
            _ => "CosmicThanatos"
        });
        public override string BossHeadTexture => Texture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 112;
            NPC.height = 112;
            NPC.damage = Damage;
            NPC.defense = Defense;
            NPC.lifeMax = Life;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(platinum: 3);
            NPC.color = ThemeColor;
            Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(Lore));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.6f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            bool enraged = NPC.life <= NPC.lifeMax * 0.5f;
            int phaseLength = enraged ? 100 : 150;
            RunPhase(target, (int)(NPC.ai[0] / phaseLength) % 3, (int)NPC.ai[0] % phaseLength, enraged);
            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 100, ThemeColor, 1.8f);
                dust.noGravity = true;
            }
        }

        protected void Hover(Vector2 destination, float speed, float inertia = 16f) => BossAIHelper.HoverTo(NPC, destination, speed, inertia);

        protected void Fan(Player target, int projectile, int count, float spread, float speed, int damage)
        {
            BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, projectile, count, spread, speed, damage);
        }

        protected void Ring(int projectile, int count, float speed, int damage, float angle = 0f)
        {
            BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, projectile, count, speed, damage, angle);
        }

        protected void Dash(Player target, float speed) => BossAIHelper.DashAt(NPC, target.Center, speed, playSound: false);

        public override void OnKill() => MarkDefeated();

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 20, 35));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentNebula, 1, 12, 20));
        }
    }

    [AutoloadBossHead]
    public class TheTrueVoid : PostSovereignBoss
    {
        protected override string AssetName => "TheTrueVoid";
        protected override string Lore => "The first silence beyond the Cosmos Sovereign, where even starlight disappears.";
        protected override int Life => 650000;
        protected override int Damage => 210;
        protected override int Defense => 95;
        protected override Color ThemeColor => new Color(78, 50, 155);
        protected override void MarkDefeated() => DownedBossSystem.downedTrueVoid = true;

        protected override void RunPhase(Player target, int phase, int timer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, -300f), 15f);
                if (timer % 48 == 0) Fan(target, ProjectileID.ShadowBeamHostile, 5, 40f, 15f, 72);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.025f) * 340f, -100f), 19f);
                if (timer % 72 == 0) Ring(ProjectileID.ShadowBeamHostile, 16, 9f, 70, NPC.ai[0] * 0.03f);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 360f, -170f), 23f, 12f);
                if (timer == 12) Dash(target, enraged ? 33f : 28f);
                if (timer % 42 == 0) Fan(target, ProjectileID.ShadowBeamHostile, 3, 16f, 18f, 78);
            }
        }
    }

    [AutoloadBossHead]
    public class CosmicChampion : PostSovereignBoss
    {
        protected override string AssetName => "CosmicChampion";
        protected override string Lore => "A champion chosen to test anyone who survives the first void.";
        protected override int Life => 760000;
        protected override int Damage => 225;
        protected override int Defense => 105;
        protected override Color ThemeColor => new Color(85, 185, 255);
        protected override void MarkDefeated() => DownedBossSystem.downedCosmicChampion = true;

        protected override void RunPhase(Player target, int phase, int timer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Cos(NPC.ai[0] * 0.025f) * 280f, -180f), 17f);
                if (timer % 45 == 0) Fan(target, ProjectileID.MartianTurretBolt, 5, 35f, 15f, 76);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2(-NPC.direction * 400f, 0f), 21f);
                if (timer == 8 || (enraged && timer == 58)) Dash(target, enraged ? 34f : 29f);
                if (timer % 62 == 0) Ring(ProjectileID.MartianTurretBolt, 12, 10f, 74, MathHelper.PiOver4);
            }
            else
            {
                Hover(target.Center + new Vector2(0f, -340f), 20f);
                if (timer % 32 == 0) Fan(target, ProjectileID.DeathLaser, 3, 14f, 17f, 80);
            }
        }
    }

    [AutoloadBossHead]
    public class TheCosmicVoid : PostSovereignBoss
    {
        protected override string AssetName => "TheCosmicVoid";
        protected override string Lore => "A hungry pocket of space that folds the surrounding stars into weapons.";
        protected override int Life => 880000;
        protected override int Damage => 240;
        protected override int Defense => 115;
        protected override Color ThemeColor => new Color(105, 65, 220);
        protected override void MarkDefeated() => DownedBossSystem.downedCosmicVoid = true;

        protected override void RunPhase(Player target, int phase, int timer, bool enraged)
        {
            float angle = NPC.ai[0] * (enraged ? 0.04f : 0.03f);
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Cos(angle) * 320f, (float)System.Math.Sin(angle) * 150f - 80f), 18f);
                if (timer % 52 == 0) Fan(target, ProjectileID.NebulaSphere, 5, 42f, 15f, 84);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(angle * 1.5f) * 200f, -330f), 21f);
                if (timer % 66 == 0) Ring(ProjectileID.NebulaSphere, enraged ? 22 : 18, 8f, 82, angle);
                if (timer % 42 == 0) Fan(target, ProjectileID.ShadowBeamHostile, 3, 12f, 18f, 86);
            }
            else
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(angle * 2f) * 370f, -120f), 25f, 12f);
                if (timer == 10) Dash(target, enraged ? 35f : 30f);
                if (timer % 38 == 0) Ring(ProjectileID.NebulaSphere, 12, 12f, 88, -angle);
            }
        }
    }

    [AutoloadBossHead]
    public class TrueCosmosVoid : PostSovereignBoss
    {
        protected override string AssetName => "TrueCosmosVoid";
        protected override string Lore => "The perfected void, shaped by the true force of the cosmos.";
        protected override int Life => 1050000;
        protected override int Damage => 255;
        protected override int Defense => 125;
        protected override Color ThemeColor => new Color(195, 75, 255);
        protected override void MarkDefeated() => DownedBossSystem.downedTrueCosmosVoid = true;

        protected override void RunPhase(Player target, int phase, int timer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.035f) * 300f, -260f), 20f);
                if (timer % 38 == 0) Fan(target, ProjectileID.NebulaLaser, 5, 34f, 18f, 94);
                if (timer % 76 == 0) Ring(ProjectileID.ShadowBeamHostile, 12, 8f, 92, NPC.ai[0] * 0.03f);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2(-NPC.direction * 420f, -70f), 23f);
                if (timer == 15) Dash(target, enraged ? 36f : 31f);
                if (timer % 42 == 0) Fan(target, ProjectileID.NebulaSphere, 7, 60f, 16f, 96);
            }
            else
            {
                if (timer == 1) BossAIHelper.TeleportNear(NPC, target.Center, 460f);
                Hover(target.Center + new Vector2(0f, -160f), 22f);
                if (timer % 60 == 0) Ring(ProjectileID.NebulaLaser, 20, 10f, 98, NPC.ai[0] * 0.04f);
            }
        }
    }

    [AutoloadBossHead]
    public class CosmosChampionOfVoid : PostSovereignBoss
    {
        protected override string AssetName => "CosmosChampionOfVoid";
        protected override string Lore => "The final champion, wielding the void as the cosmos's last trial.";
        protected override int Life => 1500000;
        protected override int Damage => 290;
        protected override int Defense => 155;
        protected override Color ThemeColor => new Color(240, 90, 215);
        protected override void MarkDefeated() => DownedBossSystem.downedCosmosChampionOfVoid = true;

        protected override void RunPhase(Player target, int phase, int timer, bool enraged)
        {
            float angle = NPC.ai[0] * (enraged ? 0.052f : 0.038f);
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Cos(angle) * 350f, -210f + (float)System.Math.Sin(angle) * 110f), 21f);
                if (timer % 40 == 0) Fan(target, ProjectileID.NebulaSphere, 7, 48f, 17f, 112);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(angle * 1.7f) * 260f, -340f), 25f);
                if (timer % 55 == 0) Ring(ProjectileID.ShadowBeamHostile, 20, 10f, 110, angle);
                if (timer % 32 == 0) Fan(target, ProjectileID.NebulaLaser, 3, 12f, 20f, 114);
            }
            else
            {
                if (timer == 1 || (enraged && timer == 55)) BossAIHelper.TeleportNear(NPC, target.Center, 440f);
                Hover(target.Center + new Vector2(-NPC.direction * 300f, -120f), 25f, 12f);
                if (timer % 38 == 0) Dash(target, enraged ? 40f : 34f);
                if (timer % 50 == 0) Ring(ProjectileID.NebulaSphere, 16, 12f, 118, -angle);
            }
        }
    }
}
