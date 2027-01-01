using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.TerrariaGods.Common.Utilities;
using GodsOnlyMod.TerrariaGods.Content.Projectiles;

namespace GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses
{
    public abstract class AstralMinibossBase : ModNPC
    {
        protected abstract string SpriteName { get; }
        protected abstract Color Tint { get; }
        protected abstract int Life { get; }
        protected abstract int ContactDamage { get; }
        protected abstract int Defense { get; }
        protected abstract int AttackPattern { get; }
        protected abstract void AddDrops(NPCLoot npcLoot);

        public override string Texture => "GodsOnlyMod/TerrariaGods/Content/NPCs/Minibosses/" + SpriteName;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 1;

        public override void SetDefaults()
        {
            NPC.width = 92;
            NPC.height = 92;
            NPC.damage = ContactDamage;
            NPC.defense = Defense;
            NPC.lifeMax = Life;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: 40);
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.npcSlots = 8f;
            NPC.color = Tint;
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
            float angle = NPC.ai[0] * (AttackPattern == 0 ? 0.022f : 0.034f);
            Vector2 offset = AttackPattern == 0
                ? new Vector2((float)System.Math.Cos(angle) * 240f, -180f + (float)System.Math.Sin(angle) * 75f)
                : new Vector2((float)System.Math.Sin(angle) * 190f, -90f + (float)System.Math.Cos(angle * 1.4f) * 90f);
            BossAIHelper.HoverTo(NPC, target.Center + offset, AttackPattern == 0 ? 13f : 17f, 18f);
            NPC.rotation = NPC.velocity.X * 0.02f;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (NPC.ai[0] % (AttackPattern == 0 ? 100f : 75f) == 0f)
            {
                if (AttackPattern == 0)
                    BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ModContent.ProjectileType<AstralSeekingShardProjectile>(), 14, 8f, ContactDamage / 3, angle);
                else
                    BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, target.Center, ModContent.ProjectileType<AstralSeekingShardProjectile>(), 7, 42f, 11f, ContactDamage / 3);
            }

            if (AttackPattern == 1 && NPC.ai[0] % 225f == 0f)
                BossAIHelper.TeleportNear(NPC, target.Center, 350f);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => AddDrops(npcLoot);
    }
}
