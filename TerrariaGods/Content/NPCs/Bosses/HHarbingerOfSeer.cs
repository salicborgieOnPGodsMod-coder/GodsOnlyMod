using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Systems;
using GodsOnlyMod.TerrariaGods.Common.Utilities;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class HarbingerOfSeer : HarbingerBoss
    {
        protected override string TextureName => "HarbingerOfSeer";

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 96;
            NPC.height = 78;
        }
        protected override int BaseDamage => 28;
        protected override int BaseDefense => 8;
        protected override int BaseLife => 3400;
        protected override int AttackProjectile => ProjectileID.NebulaLaser;
        protected override Color BossColor => new Color(100, 190, 255);
        protected override string HarbingerTitle => "The Seer watches every possible future and fights to make only one remain.";
        protected override void OnHarbingerDefeated() => DownedBossSystem.downedHarbingerOfSeer = true;

        protected override void RunAttackPhase(Player target, int phase, int phaseTimer, bool enraged)
        {
            if (phase == 0)
            {
                Hover(target.Center + new Vector2(0f, -300f), 14f, 24f);
                if (phaseTimer % 52 == 0) Fan(target, ProjectileID.NebulaLaser, 3, 10f, 18f, 50);
            }
            else if (phase == 1)
            {
                if (phaseTimer == 1) BossAIHelper.TeleportNear(NPC, target.Center, 400f);
                Hover(target.Center + new Vector2((float)System.Math.Sin(NPC.ai[0] * 0.02f) * 270f, -120f), 19f);
                if (phaseTimer % 68 == 0) Ring(ProjectileID.NebulaLaser, 12, 9f, 48, NPC.ai[0] * 0.03f);
            }
            else
            {
                Hover(target.Center + new Vector2(-NPC.direction * 360f, -180f), 21f);
                if (phaseTimer == 10) Dash(target, enraged ? 31f : 26f);
                if (phaseTimer % 38 == 0) Fan(target, ProjectileID.NebulaLaser, enraged ? 7 : 5, 46f, 16f, 55);
            }
        }
    }
}
