using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public class GodsOnlyDrivePlayer : ModPlayer
    {
        public const int MaximumCharge = 100;
        public const int BossSummonCooldownDuration = 1800;
        public int Charge { get; private set; }
        public int OverdriveTicks { get; private set; }
        public int BossSummonCooldownTicks { get; private set; }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (global::GodsOnlyMod.GodsOnlyMod.OverdriveKey != null
                && global::GodsOnlyMod.GodsOnlyMod.OverdriveKey.JustPressed
                && Charge >= MaximumCharge
                && OverdriveTicks <= 0)
            {
                Charge = 0;
                OverdriveTicks = 300;
                Main.NewText("Void Surge unleashed!", Color.White);
                SyncDriveState();
            }
        }

        public override void PostUpdate()
        {
            if (OverdriveTicks > 0)
                OverdriveTicks--;
            if (BossSummonCooldownTicks > 0)
                BossSummonCooldownTicks--;

            if (Main.GameUpdateCount % 30 != 0)
                return;

            bool bossNearby = HasNearbyBoss();
            if (bossNearby && Charge < MaximumCharge)
                Charge++;
            else if (!bossNearby && Charge > 0)
                Charge--;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss && Charge < MaximumCharge)
                Charge = Utils.Clamp(Charge + System.Math.Max(1, damageDone / 1200), 0, MaximumCharge);
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (HasNearbyBoss())
                Charge = Utils.Clamp(Charge + 8, 0, MaximumCharge);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (OverdriveTicks > 0)
                modifiers.SourceDamage *= 1.20f;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (OverdriveTicks > 0)
                modifiers.SourceDamage *= 0.80f;
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            GodsOnlyDrivePlayer clone = (GodsOnlyDrivePlayer)targetCopy;
            clone.Charge = Charge;
            clone.OverdriveTicks = OverdriveTicks;
            clone.BossSummonCooldownTicks = BossSummonCooldownTicks;
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            if (Main.GameUpdateCount % 10 != 0)
                return;

            GodsOnlyDrivePlayer clone = (GodsOnlyDrivePlayer)clientPlayer;
            if (clone.Charge != Charge || clone.OverdriveTicks != OverdriveTicks || clone.BossSummonCooldownTicks != BossSummonCooldownTicks)
                SyncDriveState();
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            if (Main.netMode == NetmodeID.Server)
                SendDrivePacket(toWho, fromWho);
        }

        public override void LoadData(Terraria.ModLoader.IO.TagCompound tag)
        {
            Charge = 0;
            OverdriveTicks = 0;
            BossSummonCooldownTicks = 0;
        }

        private bool HasNearbyBoss()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && npc.boss && Vector2.DistanceSquared(Player.Center, npc.Center) <= 2400f * 2400f)
                    return true;
            }

            return false;
        }

        private void SyncDriveState()
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                SendDrivePacket();
        }

        public void SendDrivePacket(int toWho = -1, int ignoreClient = -1)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)1);
            packet.Write((byte)Player.whoAmI);
            packet.Write((byte)Charge);
            packet.Write((short)OverdriveTicks);
            packet.Write((short)BossSummonCooldownTicks);
            packet.Send(toWho, ignoreClient);
        }

        public void ReceiveDriveState(BinaryReader reader)
        {
            Charge = Utils.Clamp((int)reader.ReadByte(), 0, MaximumCharge);
            OverdriveTicks = Utils.Clamp((int)reader.ReadInt16(), 0, 300);
            BossSummonCooldownTicks = Utils.Clamp((int)reader.ReadInt16(), 0, BossSummonCooldownDuration);
        }

        public void StartBossSummonCooldown() => BossSummonCooldownTicks = BossSummonCooldownDuration;
    }
}
