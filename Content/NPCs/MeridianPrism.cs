using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public class MeridianPrism : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = 124;
            NPC.height = 190;
            NPC.damage = 90;
            NPC.defense = 100;
            NPC.lifeMax = 850000;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
            NPC.value = 0f;
        }

        public override void AI()
        {
            if (!MeridianPrismEventSystem.Active)
            {
                NPC.active = false;
                return;
            }

            NPC.dontTakeDamage = MeridianPrismEventSystem.GuardianKills < MeridianPrismEventSystem.ShieldKillRequirement;
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 2;
            NPC.ai[0]++;
            Vector2 destination = target.Center + new Vector2(0f, -300f + (float)System.Math.Sin(NPC.ai[0] * 0.02f) * 28f);
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * 5f;
            NPC.velocity = (NPC.velocity * 34f + desired) / 35f;
            NPC.rotation = (float)System.Math.Sin(NPC.ai[0] * 0.012f) * 0.04f;

            if (NPC.ai[0] % 105f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 8f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<PrismShardProjectile>(), 72, 1f, Main.myPlayer);
            }
        }

        public override void OnKill()
        {
            if (MeridianPrismEventSystem.GuardianKills >= MeridianPrismEventSystem.ShieldKillRequirement)
                MeridianPrismEventSystem.CompleteEvent();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MeridianFragment>(), 1, 35, 55));
            npcLoot.Add(ItemDropRule.Common(ItemID.LunarBar, 1, 20, 35));
        }
    }

    public abstract class PrismGuardianBase : ModNPC
    {
        protected abstract int Role { get; }
        protected abstract int GuardianLife { get; }
        protected abstract int GuardianDamage { get; }

        public override void SetDefaults()
        {
            NPC.width = 54;
            NPC.height = 54;
            NPC.damage = GuardianDamage;
            NPC.defense = 38 + Role * 3;
            NPC.lifeMax = GuardianLife;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0.15f;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
            NPC.value = 0f;
        }

        public override void AI()
        {
            if (!MeridianPrismEventSystem.Active)
            {
                NPC.active = false;
                return;
            }

            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 2;
            NPC.ai[0]++;
            float angle = NPC.ai[0] * (0.012f + Role * 0.0015f) + Role * MathHelper.TwoPi / 7f;
            Vector2 orbit = new Vector2((float)System.Math.Cos(angle), (float)System.Math.Sin(angle)) * (220f + Role * 28f);
            Vector2 destination = Role == 2 || Role == 6
                ? target.Center + new Vector2(target.direction * -320f, -230f + orbit.Y * 0.25f)
                : target.Center + orbit;

            if (Role == 1 && NPC.ai[0] % 150f == 0f)
                NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 19f;
            else
            {
                Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * (7f + Role * 0.45f);
                NPC.velocity = (NPC.velocity * 23f + desired) / 24f;
            }

            NPC.rotation = NPC.velocity.X * 0.025f;
            int attackInterval = 78 - Role * 5;
            if (NPC.ai[0] % attackInterval == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FireAt(target);
        }

        private void FireAt(Player target)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            int count = Role % 3 == 0 ? 3 : 1;
            float spread = MathHelper.ToRadians(24f);
            for (int i = 0; i < count; i++)
            {
                float offset = count == 1 ? 0f : MathHelper.Lerp(-spread, spread, i / (float)(count - 1));
                Vector2 velocity = aim.RotatedBy(offset) * (8.5f + Role * 0.45f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<PrismShardProjectile>(), 48 + Role * 4, 1f, Main.myPlayer);
            }
        }

        public override void OnKill()
        {
            MeridianPrismEventSystem.RegisterGuardianKill();
        }
    }

    public class PrismCinderWarden : PrismGuardianBase
    {
        protected override int Role => 0;
        protected override int GuardianLife => 4200;
        protected override int GuardianDamage => 76;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismCinderWarden";
    }

    public class PrismRiftDarter : PrismGuardianBase
    {
        protected override int Role => 1;
        protected override int GuardianLife => 3200;
        protected override int GuardianDamage => 84;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismRiftDarter";
    }

    public class PrismShardMason : PrismGuardianBase
    {
        protected override int Role => 2;
        protected override int GuardianLife => 5500;
        protected override int GuardianDamage => 72;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismShardMason";
    }

    public class PrismSiphon : PrismGuardianBase
    {
        protected override int Role => 3;
        protected override int GuardianLife => 3600;
        protected override int GuardianDamage => 80;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismSiphon";
    }

    public class PrismVeilstalker : PrismGuardianBase
    {
        protected override int Role => 4;
        protected override int GuardianLife => 3400;
        protected override int GuardianDamage => 88;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismVeilstalker";
    }

    public class PrismAetherKite : PrismGuardianBase
    {
        protected override int Role => 5;
        protected override int GuardianLife => 3900;
        protected override int GuardianDamage => 78;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismAetherKite";
    }

    public class PrismRedlineSentinel : PrismGuardianBase
    {
        protected override int Role => 6;
        protected override int GuardianLife => 4800;
        protected override int GuardianDamage => 92;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PrismRedlineSentinel";
    }
}
