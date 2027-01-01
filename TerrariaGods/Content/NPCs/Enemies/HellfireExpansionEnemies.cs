using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Content.Biomes;
using GodsOnlyMod.TerrariaGods.Content.Items.MegaExpansion;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public abstract class HellfireExpansionEnemy : ModNPC
    {
        protected abstract string AssetName { get; }
        protected abstract int MovementPattern { get; }
        protected abstract int AttackProjectile { get; }
        protected abstract int BaseLife { get; }
        protected abstract int BaseDamage { get; }
        protected abstract int BaseDefense { get; }
        protected abstract Color ThemeColor { get; }
        protected virtual bool TempleOnly => false;

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/HellfireExpansion/" + AssetName;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 40;
            NPC.damage = BaseDamage;
            NPC.defense = BaseDefense;
            NPC.lifeMax = BaseLife;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = Item.buyPrice(silver: 12);
            NPC.knockBackResist = 0.35f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.color = ThemeColor;

            if (TempleOnly)
                SpawnModBiomes = new[] { ModContent.GetInstance<HellfireTempleBiome>().Type };
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!Main.hardMode)
                return 0f;

            if (TempleOnly)
                return spawnInfo.Player.InModBiome<HellfireTempleBiome>() ? 0.55f : 0f;

            return spawnInfo.Player.ZoneUnderworldHeight ? 0.16f : 0f;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.4f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            float angle = NPC.ai[0] * 0.025f;
            Vector2 offset = MovementPattern switch
            {
                0 => new Vector2((float)System.Math.Sin(angle) * 180f, -100f + (float)System.Math.Cos(angle * 0.7f) * 50f),
                1 => new Vector2((float)System.Math.Cos(angle) * 230f, (float)System.Math.Sin(angle) * 150f),
                2 => new Vector2(-NPC.direction * (NPC.ai[0] % 100f < 65f ? 280f : 70f), -40f),
                3 => new Vector2((float)System.Math.Sin(angle * 1.6f) * 150f, -200f),
                _ => new Vector2((float)System.Math.Cos(angle) * 280f, -160f + (float)System.Math.Sin(angle) * 70f)
            };

            Vector2 destination = target.Center + offset;
            float speed = MovementPattern == 2 ? 11f : 7f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(destination) * speed, 0.08f);
            NPC.rotation = NPC.velocity.X * 0.025f;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (MovementPattern == 4 ? 75f : 105f) == 0f)
            {
                Vector2 projectileVelocity = NPC.DirectionTo(target.Center) * 8f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, projectileVelocity, AttackProjectile, BaseDamage / 3, 1f, Main.myPlayer);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<InfernalCore>(), 3, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AstralShard>(), 5, 1, 2));
        }
    }

    public class CinderStalker : HellfireExpansionEnemy
    {
        protected override string AssetName => "CinderStalker";
        protected override int MovementPattern => 0;
        protected override int AttackProjectile => ProjectileID.BallofFire;
        protected override int BaseLife => 360;
        protected override int BaseDamage => 58;
        protected override int BaseDefense => 24;
        protected override Color ThemeColor => new Color(242, 77, 71);
    }

    public class AstralWisp : HellfireExpansionEnemy
    {
        protected override string AssetName => "AstralWisp";
        protected override int MovementPattern => 1;
        protected override int AttackProjectile => ProjectileID.ShadowBeamHostile;
        protected override int BaseLife => 420;
        protected override int BaseDamage => 52;
        protected override int BaseDefense => 18;
        protected override Color ThemeColor => new Color(169, 105, 255);
    }

    public class RiftHound : HellfireExpansionEnemy
    {
        protected override string AssetName => "RiftHound";
        protected override int MovementPattern => 2;
        protected override int AttackProjectile => ProjectileID.CursedFlameHostile;
        protected override int BaseLife => 520;
        protected override int BaseDamage => 66;
        protected override int BaseDefense => 28;
        protected override Color ThemeColor => new Color(91, 39, 133);
    }

    public class EmberWraith : HellfireExpansionEnemy
    {
        protected override string AssetName => "EmberWraith";
        protected override int MovementPattern => 3;
        protected override int AttackProjectile => ProjectileID.CultistBossFireBall;
        protected override int BaseLife => 390;
        protected override int BaseDamage => 60;
        protected override int BaseDefense => 20;
        protected override Color ThemeColor => new Color(255, 129, 50);
    }

    public class TempleAcolyte : HellfireExpansionEnemy
    {
        protected override string AssetName => "TempleAcolyte";
        protected override int MovementPattern => 4;
        protected override int AttackProjectile => ProjectileID.ShadowBeamHostile;
        protected override int BaseLife => 650;
        protected override int BaseDamage => 72;
        protected override int BaseDefense => 34;
        protected override Color ThemeColor => new Color(99, 220, 236);
        protected override bool TempleOnly => true;
    }
}
