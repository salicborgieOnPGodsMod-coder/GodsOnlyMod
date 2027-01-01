using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies
{
    public abstract class TrackedEnemyBase : ModNPC
    {
        protected abstract string SpriteName { get; }
        protected abstract Color Tint { get; }
        protected abstract int Life { get; }
        protected abstract int ContactDamage { get; }
        protected abstract int Defense { get; }
        protected virtual int ProjectileType => ModContent.ProjectileType<AstralSeekingShardProjectile>();
        protected abstract int DropItemType { get; }
        protected abstract int DropChanceDenominator { get; }
        protected abstract int MinDrop { get; }
        protected abstract int MaxDrop { get; }
        protected abstract int AttackPattern { get; }

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Enemies/" + SpriteName;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = ContactDamage;
            NPC.defense = Defense;
            NPC.lifeMax = Life;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = Item.buyPrice(silver: 35);
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.color = Tint;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.Y -= 0.35f;
                NPC.EncourageDespawn(10);
                return;
            }

            NPC.ai[0]++;
            float phase = NPC.ai[0] * 0.035f;
            Vector2 offset = AttackPattern switch
            {
                0 => new Vector2((float)System.Math.Sin(phase) * 100f, -70f),
                1 => new Vector2((float)System.Math.Cos(phase) * 150f, (float)System.Math.Sin(phase * 1.5f) * 90f),
                _ => new Vector2(NPC.direction * 180f, -90f + (float)System.Math.Sin(phase) * 40f)
            };
            BossAIHelper.HoverTo(NPC, target.Center + offset, AttackPattern == 2 ? 11f : 8f, 14f);
            NPC.rotation = NPC.velocity.X * 0.025f;

            if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % (AttackPattern == 1 ? 95f : 120f) == 0f)
            {
                int count = AttackPattern == 1 ? 5 : AttackPattern == 2 ? 3 : 1;
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ProjectileType, count, AttackPattern == 1 ? 45f : 18f, 8f, ContactDamage / 2);
            }

            if (AttackPattern == 2 && Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[0] % 240f == 0f)
                BossAIHelper.TeleportNear(NPC, target.Center, 240f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            if (DropChanceDenominator <= 1)
                npcLoot.Add(ItemDropRule.Common(DropItemType, 1, MinDrop, MaxDrop));
            else
                npcLoot.Add(ItemDropRule.Common(DropItemType, DropChanceDenominator, MinDrop, MaxDrop));
        }
    }
}
