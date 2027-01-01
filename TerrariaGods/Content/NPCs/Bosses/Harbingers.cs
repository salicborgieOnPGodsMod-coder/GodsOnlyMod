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
    public abstract class HarbingerBoss : ModNPC
    {
        protected abstract string TextureName { get; }
        protected abstract int BaseDamage { get; }
        protected abstract int BaseDefense { get; }
        protected abstract int BaseLife { get; }
        protected abstract int AttackProjectile { get; }
        protected abstract Color BossColor { get; }
        protected abstract string HarbingerTitle { get; }

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/Harbingers/" + TextureName;
        public override string BossHeadTexture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Bosses/Harbingers/" + TextureName + "_Head";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 96;
            NPC.height = 78;
            NPC.damage = BaseDamage;
            NPC.defense = BaseDefense;
            NPC.lifeMax = BaseLife;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.color = BossColor;
            Music = MusicLoader.GetMusicSlot($"GodsOnlyMod/Sounds/Music/{TextureName}Theme");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(HarbingerTitle));
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            bool enraged = NPC.life <= NPC.lifeMax * 0.5f;
            int phaseLength = enraged ? 105 : 150;
            int phase = (int)(NPC.ai[0] / phaseLength) % 3;
            int phaseTimer = (int)NPC.ai[0] % phaseLength;
            RunAttackPhase(target, phase, phaseTimer, enraged);
            NPC.rotation = NPC.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver2;

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 100, BossColor, 1.6f);
                dust.noGravity = true;
            }
        }

        protected abstract void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged);

        protected void Hover(Vector2 destination, float speed, float inertia = 18f) => BossAIHelper.HoverTo(NPC, destination, speed, inertia);

        protected void Fan(Player target, int projectileType, int count, float spread, float speed, int damage)
        {
            BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, projectileType, count, spread, speed, System.Math.Max(8, damage / 3));
        }

        protected void Ring(int projectileType, int count, float speed, int damage, float angle = 0f)
        {
            BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, projectileType, count, speed, System.Math.Max(8, damage / 3), angle);
        }

        protected void Dash(Player target, float speed) => BossAIHelper.DashAt(NPC, target.Center, speed, playSound: false);

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.FallenStar, 1, 20, 35));
        }

        protected virtual void OnHarbingerDefeated()
        {
        }

        public override void OnKill() => OnHarbingerDefeated();
    }

    [AutoloadBossHead]
    public class HarbingerOfSoul : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfSoul";
        protected override int BaseDamage => 30;
        protected override int BaseDefense => 10;
        protected override int BaseLife => 3800;
        protected override int AttackProjectile => ProjectileID.ShadowBeamHostile;
        protected override Color BossColor => new Color(155, 105, 255);
        protected override string HarbingerTitle => "A vessel of wandering souls, bound to the silent spaces between stars.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfSoul = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            float radius = phase == 0 ? 300f : 190f;
            float angle = NPC.ai[0] * (enraged ? 0.035f : 0.025f);
            Hover(target.Center + new Vector2((float)System.Math.Cos(angle) * radius, (float)System.Math.Sin(angle) * radius - 80f), enraged ? 20f : 15f);
            if (phase == 0 && phaseTimer % 38 == 0) Fan(target, ProjectileID.ShadowBeamHostile, 3, 18f, 14f, 48);
            if (phase == 1 && phaseTimer % 70 == 0) Ring(ProjectileID.ShadowBeamHostile, enraged ? 18 : 14, 8f, 48, angle);
            if (phase == 2 && phaseTimer % 50 == 0) Fan(target, ProjectileID.ShadowBeamHostile, enraged ? 7 : 5, 55f, 15f, 50);
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfSpirit : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfSpirit";
        protected override int BaseDamage => 32;
        protected override int BaseDefense => 12;
        protected override int BaseLife => 4200;
        protected override int AttackProjectile => ProjectileID.CultistBossFireBall;
        protected override Color BossColor => new Color(130, 235, 255);
        protected override string HarbingerTitle => "A restless spirit that tears through the boundary between worlds.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfSpirit = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.025f) * 280f, -250f), 16f);
                if (phaseTimer % 42 == 0) Fan(target, ProjectileID.CultistBossFireBall, 5, 35f, 13f, 46);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2(-NPC.direction * 360f, -60f), 22f, 12f);
                if (phaseTimer == 12) Dash(target, enraged ? 30f : 25f);
                if (phaseTimer % 55 == 0) Ring(ProjectileID.CultistBossFireBall, 10, 8f, 45, NPC.ai[0] * 0.04f);
            }
            else
            {
                Hover(target.Center + new Vector2(0f, -330f), 18f);
                if (phaseTimer % 33 == 0) Fan(target, ProjectileID.CultistBossFireBall, enraged ? 7 : 5, 70f, 16f, 50);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfDecay : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfDecay";
        protected override int BaseDamage => 34;
        protected override int BaseDefense => 15;
        protected override int BaseLife => 4800;
        protected override int AttackProjectile => ProjectileID.CursedFlameHostile;
        protected override Color BossColor => new Color(140, 195, 90);
        protected override string HarbingerTitle => "Decay follows wherever this ancient herald passes.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfDecay = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, 240f + (float)System.Math.Sin(NPC.ai[0] * 0.02f) * 45f), 12f);
                if (phaseTimer % 48 == 0) Fan(target, ProjectileID.CursedFlameHostile, 5, 28f, 11f, 52);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.02f) * 340f, -140f), 17f);
                if (phaseTimer % 72 == 0) Ring(ProjectileID.CursedFlameHostile, 12, 7f, 50, NPC.ai[0] * -0.025f);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 300f, -190f), 21f, 13f);
                if (phaseTimer == 10) Dash(target, enraged ? 27f : 22f);
                if (phaseTimer % 40 == 0) Fan(target, ProjectileID.CursedFlameHostile, 3, 12f, 16f, 54);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfDeath : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfDeath";
        protected override int BaseDamage => 36;
        protected override int BaseDefense => 17;
        protected override int BaseLife => 5600;
        protected override int AttackProjectile => ProjectileID.InfernoHostileBolt;
        protected override Color BossColor => new Color(210, 60, 75);
        protected override string HarbingerTitle => "The final silence takes shape beneath this herald's gaze.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfDeath = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, -280f), 14f);
                if (phaseTimer % 55 == 0) Fan(target, ProjectileID.InfernoHostileBolt, 5, 38f, 13f, 58);
            }
            else if (phase == 1)
            {
                if (phaseTimer == 1) BossAIHelper.TeleportNear(NPC, target.Center, 420f);
                Hover(target.Center + new Vector2(0f, -100f), 17f);
                if (phaseTimer % 65 == 0) Ring(ProjectileID.InfernoHostileBolt, enraged ? 20 : 16, 9f, 58, NPC.ai[0] * 0.035f);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 320f, -80f), 23f, 12f);
                if (phaseTimer == 15 || (enraged && phaseTimer == 60)) Dash(target, enraged ? 31f : 27f);
                if (phaseTimer % 52 == 0) Fan(target, ProjectileID.InfernoHostileBolt, 3, 16f, 17f, 62);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfLies : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfLies";
        protected override int BaseDamage => 38;
        protected override int BaseDefense => 20;
        protected override int BaseLife => 6200;
        protected override int AttackProjectile => ProjectileID.NebulaSphere;
        protected override Color BossColor => new Color(210, 80, 210);
        protected override string HarbingerTitle => "Every promise from this herald hides another cosmic deception.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfLies = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.055f) * 370f, -160f), 20f, 12f);
                if (phaseTimer % 36 == 0) Fan(target, ProjectileID.NebulaSphere, 3, 24f, 15f, 48);
            }
            else if (phase == 1)
            {
                if (phaseTimer == 1) BossAIHelper.TeleportNear(NPC, target.Center, 320f);
                Hover(target.Center + new Vector2((float)System.Math.Cos(NPC.ai[0] * 0.04f) * 230f, -60f), 23f);
                if (phaseTimer % 58 == 0) Ring(ProjectileID.NebulaSphere, 12, 8f, 50, NPC.ai[0] * 0.07f);
            }
            else
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.09f) * 290f, -240f), 25f, 10f);
                if (phaseTimer % 30 == 0) Fan(target, ProjectileID.NebulaSphere, enraged ? 7 : 5, 65f, 16f, 52);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfTruth : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfTruth";
        protected override int BaseDamage => 40;
        protected override int BaseDefense => 22;
        protected override int BaseLife => 7000;
        protected override int AttackProjectile => ProjectileID.NebulaLaser;
        protected override Color BossColor => new Color(245, 220, 140);
        protected override string HarbingerTitle => "An unflinching herald that reveals what the cosmos has hidden.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfTruth = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, -320f), 13f, 24f);
                if (phaseTimer % 52 == 0) Fan(target, ProjectileID.NebulaLaser, 3, 8f, 18f, 55);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2(-NPC.direction * 390f, -100f), 18f);
                if (phaseTimer % 70 == 0) Fan(target, ProjectileID.NebulaLaser, 7, 55f, 13f, 53);
                if (phaseTimer % 105 == 0) Ring(ProjectileID.NebulaLaser, 8, 8f, 52, MathHelper.PiOver4);
            }
            else
            {
                Hover(target.Center + new Vector2(0f, -180f), 18f);
                if (phaseTimer == 8) Dash(target, enraged ? 30f : 24f);
                if (phaseTimer % 48 == 0) Fan(target, ProjectileID.NebulaLaser, 5, 20f, 17f, 57);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfCosmos : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfCosmos";
        protected override int BaseDamage => 42;
        protected override int BaseDefense => 25;
        protected override int BaseLife => 8200;
        protected override int AttackProjectile => ProjectileID.NebulaSphere;
        protected override Color BossColor => new Color(120, 90, 255);
        protected override string HarbingerTitle => "A herald of the endless cosmos, carrying the weight of distant galaxies.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfCosmos = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            float angle = NPC.ai[0] * (enraged ? 0.04f : 0.03f);
            if (phase == 0)
            {
                Hover(target.Center + new Vector2((float)System.Math.Cos(angle) * 330f, (float)System.Math.Sin(angle) * 170f - 100f), 17f);
                if (phaseTimer % 45 == 0) Fan(target, ProjectileID.NebulaSphere, 5, 32f, 14f, 58);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(angle * 1.5f) * 190f, -310f), 21f);
                if (phaseTimer % 64 == 0) Ring(ProjectileID.NebulaSphere, enraged ? 20 : 16, 8f, 56, angle);
                if (phaseTimer % 48 == 0) Fan(target, ProjectileID.NebulaLaser, 3, 12f, 18f, 55);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 360f, -100f), 25f, 12f);
                if (phaseTimer == 10) Dash(target, enraged ? 32f : 27f);
                if (phaseTimer % 38 == 0) Ring(ProjectileID.NebulaSphere, 12, 11f, 60, -angle);
            }
        }
    }

    [AutoloadBossHead]
    public class HarbingerOfLife : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfLife";
        protected override int BaseDamage => 44;
        protected override int BaseDefense => 27;
        protected override int BaseLife => 9000;
        protected override int AttackProjectile => ProjectileID.MartianTurretBolt;
        protected override Color BossColor => new Color(110, 225, 125);
        protected override string HarbingerTitle => "Life blooms in strange forms wherever this herald travels.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfLife = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, -230f + (float)System.Math.Sin(NPC.ai[0] * 0.03f) * 80f), 14f);
                if (phaseTimer % 45 == 0) Fan(target, ProjectileID.MartianTurretBolt, 5, 45f, 12f, 50);
            }
            else if (phase == 1)
            {
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.02f) * 340f, 90f), 18f);
                if (phaseTimer % 75 == 0) Ring(ProjectileID.MartianTurretBolt, 14, 7f, 52, NPC.ai[0] * 0.025f);
                if (phaseTimer % 55 == 0) Fan(target, ProjectileID.MartianTurretBolt, 3, 18f, 16f, 53);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 300f, -230f), 22f, 13f);
                if (phaseTimer == 12) Dash(target, enraged ? 29f : 24f);
                if (phaseTimer % 36 == 0) Fan(target, ProjectileID.MartianTurretBolt, enraged ? 7 : 5, 60f, 14f, 55);
            }
        }
    }
}
