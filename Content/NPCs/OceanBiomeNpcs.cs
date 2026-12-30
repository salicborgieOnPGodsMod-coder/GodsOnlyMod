using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public abstract class OceanEnemyBase : ModNPC
    {
        protected abstract int Role { get; }
        protected abstract int Life { get; }
        protected abstract int Damage { get; }
        protected abstract int Defense { get; }
        protected abstract float SpawnWeight { get; }
        protected virtual bool IsBoss => false;
        protected virtual bool PostMoonLordOnly => false;

        public override void SetDefaults()
        {
            NPC.width = IsBoss ? 112 : 48;
            NPC.height = IsBoss ? 96 : 48;
            NPC.damage = Damage;
            NPC.defense = Defense;
            NPC.lifeMax = Life;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.knockBackResist = IsBoss ? 0f : 0.1f;
            NPC.aiStyle = -1;
            NPC.npcSlots = IsBoss ? 6f : 1f;
            NPC.boss = IsBoss;
            NPC.netAlways = IsBoss;
            NPC.value = IsBoss ? Item.buyPrice(gold: 25) : Item.buyPrice(silver: 15);
        }

        protected virtual bool InSpawnBiome(VoidBiomePlayer biome)
        {
            return biome.OceanBelowActive || biome.MarianaTrenchActive || biome.UndergroundVoidActive;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (PostMoonLordOnly && !NPC.downedMoonlord)
                return 0f;

            return InSpawnBiome(spawnInfo.Player.GetModPlayer<VoidBiomePlayer>()) ? SpawnWeight : 0f;
        }

        public override void AI()
        {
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
            int phase = NPC.life * 3 <= NPC.lifeMax ? 2 : NPC.life * 3 <= NPC.lifeMax * 2 ? 1 : 0;
            Vector2 toTarget = target.Center - NPC.Center;
            Vector2 aim = toTarget.SafeNormalize(Vector2.UnitY);
            Vector2 desired;

            if (Role == 1)
                desired = new Vector2(target.Center.X - NPC.Center.X, -90f + (float)System.Math.Sin(NPC.ai[0] * 0.045f) * 55f).SafeNormalize(Vector2.UnitY) * (8f + phase * 2f);
            else if (Role == 2 || Role == 3 || Role == 8 || Role == 10)
            {
                float orbit = NPC.ai[0] * (Role == 10 ? 0.012f : 0.02f) + NPC.whoAmI;
                Vector2 offset = new Vector2((float)System.Math.Cos(orbit), (float)System.Math.Sin(orbit)) * (Role == 10 ? 300f : 180f);
                desired = (target.Center + offset - NPC.Center).SafeNormalize(Vector2.Zero) * (7f + phase * 2f);
            }
            else if (Role == 11)
            {
                float coil = (float)System.Math.Sin(NPC.ai[0] * 0.035f) * (0.25f + phase * 0.12f);
                desired = aim.RotatedBy(coil) * (11f + phase * 5f);
            }
            else
                desired = aim * (Role == 7 ? 8f + phase * 5f : 8f + phase * 2f);

            bool charge = Role == 4 && NPC.ai[0] % 160f == 0f
                || Role == 5 && NPC.ai[0] % 110f == 0f
                || Role == 7 && NPC.ai[0] % (phase == 2 ? 95f : 150f) == 0f;
            if (charge)
            {
                NPC.velocity = aim * (Role == 7 ? 25f + phase * 4f : 19f + phase * 3f);
                NPC.netUpdate = true;
            }
            else
            {
                float inertia = Role == 7 ? 20f : 25f;
                NPC.velocity = (NPC.velocity * (inertia - 1f) + desired) / inertia;
            }

            NPC.rotation = Role == 2 || Role == 3 || Role == 8 || Role == 10 ? 0f : NPC.velocity.ToRotation();
            if (Role == 4 && NPC.ai[0] % 160f > 105f)
                NPC.alpha = (int)MathHelper.Lerp(0f, 210f, (NPC.ai[0] % 160f - 105f) / 55f);
            else
                NPC.alpha = 0;

            int attackInterval = Role == 7 ? 135 - phase * 20 : IsBoss ? 90 - phase * 15 : 150 - phase * 20;
            if (NPC.ai[0] % attackInterval == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                FireAttack(target, phase, aim);
        }

        private void FireAttack(Player target, int phase, Vector2 aim)
        {
            if (Role == 11)
            {
                int tornadoCount = 3 + phase * 2;
                for (int i = 0; i < tornadoCount; i++)
                {
                    float angle = MathHelper.Lerp(-0.7f, 0.7f, i / (float)(tornadoCount - 1));
                    Vector2 velocity = aim.RotatedBy(angle) * (8f + phase * 2f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                        ModContent.ProjectileType<AbyssalTornadoProjectile>(), 100 + phase * 25, 1f, Main.myPlayer);
                }

                if (phase >= 1 && NPC.ai[0] % 270f == 0f)
                {
                    for (int i = 0; i < phase + 1; i++)
                        NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-180, 181),
                            (int)NPC.Center.Y + Main.rand.Next(-120, 121), ModContent.NPCType<TrenchEel>());
                }
                return;
            }

            if (Role == 7 || Role == 6 || Role == 9)
            {
                int count = Role == 7 ? 3 + phase : 5;
                for (int i = 0; i < count; i++)
                {
                    float angle = count == 1 ? 0f : MathHelper.Lerp(-0.75f, 0.75f, i / (float)(count - 1));
                    Vector2 velocity = aim.RotatedBy(angle) * (Role == 7 ? 9f + phase * 2f : 7f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                        ModContent.ProjectileType<OceanShockwaveProjectile>(), Damage / 2 + phase * 8, 1f, Main.myPlayer);
                }
                return;
            }

            int projectileType = Role == 3 || Role == 10
                ? ModContent.ProjectileType<VoidWormLaserProjectile>()
                : ModContent.ProjectileType<VoidWormOrbProjectile>();
            int projectileCount = Role == 2 || Role == 8 ? 3 : 1;
            for (int i = 0; i < projectileCount; i++)
            {
                float angle = projectileCount == 1 ? 0f : MathHelper.Lerp(-0.24f, 0.24f, i / (float)(projectileCount - 1));
                Vector2 velocity = aim.RotatedBy(angle) * (Role == 3 || Role == 10 ? 18f : 8f + phase * 2f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, Damage / 2 + phase * 8, 1f, Main.myPlayer);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), IsBoss ? 1 : 4, IsBoss ? 6 : 1, IsBoss ? 12 : 2));
        }
    }

    public class VoidSlime : OceanEnemyBase
    {
        protected override int Role => 0;
        protected override int Life => 2400;
        protected override int Damage => 75;
        protected override int Defense => 28;
        protected override float SpawnWeight => 0.06f;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidSlime";
    }

    public class VoidCrawler : OceanEnemyBase
    {
        protected override int Role => 1;
        protected override int Life => 4200;
        protected override int Damage => 95;
        protected override int Defense => 42;
        protected override float SpawnWeight => 0.035f;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidCrawler";
    }

    public class VoidEye : OceanEnemyBase
    {
        protected override int Role => 2;
        protected override int Life => 3200;
        protected override int Damage => 88;
        protected override int Defense => 32;
        protected override float SpawnWeight => 0.025f;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidEye";
    }

    public class VoidDrone : OceanEnemyBase
    {
        protected override int Role => 3;
        protected override int Life => 5200;
        protected override int Damage => 105;
        protected override int Defense => 48;
        protected override float SpawnWeight => 0.012f;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidDrone";
    }

    public class VoidStalker : OceanEnemyBase
    {
        protected override int Role => 4;
        protected override int Life => 12000;
        protected override int Damage => 135;
        protected override int Defense => 65;
        protected override float SpawnWeight => 0.003f;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/VoidStalker";
    }

    public class TrenchEel : OceanEnemyBase
    {
        protected override int Role => 5;
        protected override int Life => 5400;
        protected override int Damage => 105;
        protected override int Defense => 38;
        protected override float SpawnWeight => 0.045f;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.MarianaTrenchActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/TrenchEel";
    }

    public class PressureJelly : OceanEnemyBase
    {
        protected override int Role => 6;
        protected override int Life => 6800;
        protected override int Damage => 110;
        protected override int Defense => 42;
        protected override float SpawnWeight => 0.035f;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.MarianaTrenchActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/PressureJelly";
    }

    public class ColossalShark : OceanEnemyBase
    {
        protected override int Role => 7;
        protected override int Life => 260000;
        protected override int Damage => 145;
        protected override int Defense => 85;
        protected override float SpawnWeight => 0.0003f;
        protected override bool IsBoss => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.MarianaTrenchActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/ColossalShark";

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (NPC.life * 2 < NPC.lifeMax)
                NPC.damage = 190;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WormTooth>(), 1, 12, 20));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TrenchScale>(), 1, 18, 30));
        }
    }

    public class DreadAngler : OceanEnemyBase
    {
        protected override int Role => 8;
        protected override int Life => 190000;
        protected override int Damage => 130;
        protected override int Defense => 75;
        protected override float SpawnWeight => 0.0002f;
        protected override bool IsBoss => true;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/DreadAngler";
    }

    public class AbyssalColossus : OceanEnemyBase
    {
        protected override int Role => 9;
        protected override int Life => 320000;
        protected override int Damage => 165;
        protected override int Defense => 110;
        protected override float SpawnWeight => 0.00015f;
        protected override bool IsBoss => true;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/AbyssalColossus";
    }

    public class HollowLeviathan : OceanEnemyBase
    {
        protected override int Role => 10;
        protected override int Life => 280000;
        protected override int Damage => 155;
        protected override int Defense => 90;
        protected override float SpawnWeight => 0.00015f;
        protected override bool IsBoss => true;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/HollowLeviathan";
    }

    public class AbyssalDuke : OceanEnemyBase
    {
        protected override int Role => 11;
        protected override int Life => 520000;
        protected override int Damage => 155;
        protected override int Defense => 95;
        protected override float SpawnWeight => 0f;
        protected override bool IsBoss => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.OceanBelowActive;
        public override string Texture => "GodsOnlyMod/Content/NPCs/AbyssalDuke";

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), 1, 35, 55));
            npcLoot.Add(ItemDropRule.Common(ItemID.FragmentNebula, 1, 25, 40));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalFang>(), 1, 1, 2));
        }
    }

    public class LivingDarkness : OceanEnemyBase
    {
        protected override int Role => 12;
        protected override int Life => 36000;
        protected override int Damage => 180;
        protected override int Defense => 80;
        protected override float SpawnWeight => 0f;
        protected override bool IsBoss => false;
        protected override bool PostMoonLordOnly => true;
        protected override bool InSpawnBiome(VoidBiomePlayer biome) => biome.UndergroundVoidActive && !biome.HasVoidDivingSuit;
        public override string Texture => "GodsOnlyMod/Content/NPCs/LivingDarkness";

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead || !target.GetModPlayer<VoidBiomePlayer>().UndergroundVoidActive)
            {
                NPC.active = false;
                return;
            }

            if (target.GetModPlayer<VoidBiomePlayer>().HasVoidDivingSuit)
            {
                NPC.active = false;
                return;
            }

            NPC.timeLeft = 2;
            NPC.ai[0]++;
            Vector2 toTarget = target.Center - NPC.Center;
            Vector2 desired = toTarget.SafeNormalize(Vector2.UnitX) * (NPC.ai[0] % 180f > 130f ? 19f : 8f);
            NPC.velocity = (NPC.velocity * 17f + desired) / 18f;
            NPC.rotation = NPC.velocity.ToRotation();
            NPC.alpha = (int)(70f + 50f * (float)System.Math.Sin(NPC.ai[0] * 0.035f));

            if (NPC.ai[0] % 180f == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 velocity = toTarget.SafeNormalize(Vector2.UnitY) * 16f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                    ModContent.ProjectileType<VoidWormOrbProjectile>(), 135, 1f, Main.myPlayer);
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), 1, 3, 6));
        }
    }
}
