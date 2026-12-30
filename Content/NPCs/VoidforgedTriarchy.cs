using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Core;

namespace GodsOnlyMod.Content.NPCs
{
    public abstract class VoidforgedMachine : ModNPC
    {
        protected abstract int MachineIndex { get; }
        protected abstract int MaximumLife { get; }
        protected abstract float MachineScale { get; }
        protected abstract string MachineTexture { get; }

        public override string Texture => MachineTexture;

        public override void SetDefaults()
        {
            NPC.width = 190;
            NPC.height = 190;
            NPC.damage = VoidforgedTriarchySystem.Stage == VoidforgedTriarchySystem.ReforgedPhase ? 340 : 235;
            NPC.defense = VoidforgedTriarchySystem.Stage == VoidforgedTriarchySystem.ReforgedPhase ? 105 : 175;
            NPC.lifeMax = MaximumLife;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.value = 0f;
            NPC.npcSlots = 12f;
            NPC.aiStyle = -1;
            NPC.netAlways = true;
            NPC.scale = MachineScale;
            Music = MusicLoader.GetMusicSlot(ModLoader.GetMod("GodsOnlyMusic"), "Sounds/Music/VoidforgedTriarchy");
        }

        public override void AI()
        {
            int stage = VoidforgedTriarchySystem.Stage;
            if (MachineIndex == 0 && NPC.localAI[1] != stage)
            {
                NPC.localAI[1] = stage;
                if (Main.netMode != NetmodeID.Server)
                {
                    string key = stage == VoidforgedTriarchySystem.SoloPhase
                        ? "Mods.GodsOnlyMod.BossAnnouncements.VoidforgedAwakens"
                        : stage == VoidforgedTriarchySystem.TrioPhase
                            ? "Mods.GodsOnlyMod.BossAnnouncements.VoidforgedTrio"
                            : "Mods.GodsOnlyMod.BossAnnouncements.VoidforgedReforged";
                    Main.NewText(Language.GetTextValue(key), new Color(190, 117, 244));
                }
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
            bool reforged = stage == VoidforgedTriarchySystem.ReforgedPhase;
            float timer = NPC.ai[0];
            float speed = reforged ? 21f : 15f;
            float orbit = (float)System.Math.Sin(timer * (reforged ? 0.036f : 0.024f));

            if (MachineIndex == 0)
            {
                Vector2 destination = target.Center + new Vector2(orbit * 360f, -280f + (float)System.Math.Cos(timer * 0.02f) * 70f);
                MoveToward(destination, speed, 0.09f);
                int cadence = reforged ? 44 : 68;
                if (timer % cadence == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                    FireFan(target, reforged ? 7 : 5, reforged ? 0.9f : 0.65f, reforged ? 195 : 145);

                if (stage == VoidforgedTriarchySystem.SoloPhase && NPC.life <= NPC.lifeMax / 5 && Main.netMode != NetmodeID.MultiplayerClient)
                    VoidforgedTriarchySystem.BeginTrioPhase(NPC);
            }
            else if (MachineIndex == 1)
            {
                if (timer % 180f < 34f)
                {
                    Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                    NPC.velocity = Vector2.Lerp(NPC.velocity, aim * (reforged ? 32f : 25f), 0.13f);
                }
                else
                {
                    MoveToward(target.Center + new Vector2(430f, 40f + orbit * 180f), speed * 0.7f, 0.08f);
                }

                int cadence = reforged ? 76 : 108;
                if (timer > 20f && timer % cadence == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                    FireRing(reforged ? 10 : 7, reforged ? 165 : 125);
            }
            else
            {
                Vector2 destination = target.Center + new Vector2(-orbit * 250f, -440f + (float)System.Math.Cos(timer * 0.018f) * 90f);
                MoveToward(destination, speed * 0.9f, 0.075f);
                NPC.rotation = orbit * 0.18f;
                int cadence = reforged ? 56 : 84;
                if (timer % cadence == 0f && Main.netMode != NetmodeID.MultiplayerClient)
                    FireRain(target, reforged ? 7 : 5, reforged ? 175 : 130);
            }
        }

        public override bool CheckDead()
        {
            if (MachineIndex == 0 && VoidforgedTriarchySystem.Stage == VoidforgedTriarchySystem.SoloPhase)
            {
                VoidforgedTriarchySystem.BeginTrioPhase(NPC);
                return false;
            }

            return true;
        }

        public override void OnKill()
        {
            VoidforgedTriarchySystem.RecordMachineDefeat(NPC);
        }

        private void MoveToward(Vector2 destination, float speed, float inertia)
        {
            Vector2 desired = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * speed;
            NPC.velocity = NPC.velocity * (1f - inertia) + desired * inertia;
            NPC.rotation = NPC.velocity.X * 0.006f;
        }

        private void FireFan(Player target, int count, float spread, int damage)
        {
            Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(count - 1));
                SpawnShard(aim.RotatedBy(angle) * 13f, damage);
            }
        }

        private void FireRing(int count, int damage)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = MathHelper.TwoPi * i / count + NPC.ai[0] * 0.01f;
                SpawnShard(angle.ToRotationVector2() * 9f, damage);
            }
        }

        private void FireRain(Player target, int count, int damage)
        {
            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) * 0.5f) * 92f;
                Vector2 origin = new Vector2(target.Center.X + offset, target.Center.Y - 560f);
                Vector2 velocity = (target.Center - origin).SafeNormalize(Vector2.UnitY) * 12f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), origin, velocity, ModContent.ProjectileType<VoidforgedShard>(), damage, 1f, Main.myPlayer);
            }
        }

        private void SpawnShard(Vector2 velocity, int damage)
        {
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<VoidforgedShard>(), damage, 1f, Main.myPlayer);
        }
    }

    public class VoidforgedAxiom : VoidforgedMachine
    {
        protected override int MachineIndex => 0;
        protected override int MaximumLife => 3400000;
        protected override float MachineScale => 1.65f;
        protected override string MachineTexture => "GodsOnlyMod/Content/NPCs/VoidforgedAxiom";
    }

    public class VoidforgedVantor : VoidforgedMachine
    {
        protected override int MachineIndex => 1;
        protected override int MaximumLife => 3200000;
        protected override float MachineScale => 1.8f;
        protected override string MachineTexture => "GodsOnlyMod/Content/NPCs/VoidforgedVantor";
    }

    public class VoidforgedSeraphel : VoidforgedMachine
    {
        protected override int MachineIndex => 2;
        protected override int MaximumLife => 3000000;
        protected override float MachineScale => 1.6f;
        protected override string MachineTexture => "GodsOnlyMod/Content/NPCs/VoidforgedSeraphel";
    }
}
