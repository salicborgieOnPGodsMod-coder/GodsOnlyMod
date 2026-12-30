using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class AetherfallEventSystem : ModSystem
    {
        public const int EnemyKillsForSentinel = 8;
        public const int EnemyKillsForBoss = 14;

        public static bool Active { get; private set; }
        public static bool DownedSentinel { get; private set; }
        public static bool DownedAetherfall { get; private set; }
        public static int EnemyKills { get; private set; }
        private static bool sentinelSpawned;
        private static bool bossSpawned;
        private static int spawnTimer;

        public static void BeginEvent()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Active || DownedAetherfall || !NPC.downedMoonlord)
                return;

            Active = true;
            DownedSentinel = false;
            EnemyKills = 0;
            sentinelSpawned = false;
            bossSpawned = false;
            spawnTimer = 0;
            if (Main.netMode != NetmodeID.Server)
                Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.AetherfallStarted"), new Color(90, 210, 255));
            SyncWorld();
        }

        public override void OnWorldLoad() => ResetEvent();
        public override void OnWorldUnload() => ResetEvent();

        public override void SaveWorldData(TagCompound tag)
        {
            if (DownedAetherfall)
                tag["DownedAetherfall"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DownedAetherfall = tag.ContainsKey("DownedAetherfall") && tag.GetBool("DownedAetherfall");
            Active = false;
            DownedSentinel = false;
            EnemyKills = 0;
            sentinelSpawned = false;
            bossSpawned = false;
            spawnTimer = 0;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Active);
            writer.Write(DownedSentinel);
            writer.Write(DownedAetherfall);
            writer.Write((byte)EnemyKills);
            writer.Write(sentinelSpawned);
            writer.Write(bossSpawned);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Active = reader.ReadBoolean();
            DownedSentinel = reader.ReadBoolean();
            DownedAetherfall = reader.ReadBoolean();
            EnemyKills = Utils.Clamp((int)reader.ReadByte(), 0, EnemyKillsForBoss);
            sentinelSpawned = reader.ReadBoolean();
            bossSpawned = reader.ReadBoolean();
        }

        public override void PostUpdateWorld()
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Player target = FindTarget();
            if (target == null)
                return;

            spawnTimer++;
            if (spawnTimer < 120)
                return;
            spawnTimer = 0;

            if (EnemyKills < EnemyKillsForBoss && CountEventEnemies() < 3)
                SpawnNpc(target, ModContent.NPCType<AetherfallScout>(), Main.rand.Next(-500, 501), Main.rand.Next(-360, 81));

            if (EnemyKills >= EnemyKillsForSentinel && !sentinelSpawned && !DownedSentinel
                && SpawnNpc(target, ModContent.NPCType<AetherfallSentinel>(), 0, -300))
            {
                sentinelSpawned = true;
                if (Main.netMode != NetmodeID.Server)
                    Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.AetherfallSentinel"), new Color(112, 218, 255));
                SyncWorld();
            }

            if (EnemyKills >= EnemyKillsForBoss && DownedSentinel && !bossSpawned
                && !NPC.AnyNPCs(ModContent.NPCType<AetherfallSovereign>())
                && SpawnNpc(target, ModContent.NPCType<AetherfallSovereign>(), 0, -340))
            {
                bossSpawned = true;
                if (Main.netMode != NetmodeID.Server)
                    Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.BossAnnouncements.AetherfallSovereign"), new Color(175, 148, 255));
                SyncWorld();
            }
        }

        public static void RegisterScoutKill()
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            EnemyKills = Utils.Clamp(EnemyKills + 1, 0, EnemyKillsForBoss);
            SyncWorld();
        }

        public static void RegisterSentinelKill()
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            DownedSentinel = true;
            SyncWorld();
        }

        public static void CompleteEvent()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Active = false;
            DownedSentinel = true;
            DownedAetherfall = true;
            if (Main.netMode != NetmodeID.Server)
                Main.NewText(Language.GetTextValue("Mods.GodsOnlyMod.Events.Aetherfall.Completed"), new Color(255, 225, 125));
            SyncWorld();
        }

        private static int CountEventEnemies()
        {
            int count = 0;
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && (npc.type == ModContent.NPCType<AetherfallScout>()
                    || npc.type == ModContent.NPCType<AetherfallSentinel>()))
                    count++;
            }

            return count;
        }

        private static Player FindTarget()
        {
            foreach (Player player in Main.player)
            {
                if (player.active && !player.dead)
                    return player;
            }

            return null;
        }

        private static bool SpawnNpc(Player player, int type, int offsetX, int offsetY)
        {
            int x = Utils.Clamp((int)player.Center.X + offsetX, 80, Main.maxTilesX * 16 - 80);
            int y = Utils.Clamp((int)player.Center.Y + offsetY, 80, Main.maxTilesY * 16 - 80);
            int index = NPC.NewNPC(player.GetSource_FromThis(), x, y, type);
            return index >= 0 && index < Main.maxNPCs;
        }

        private static void ResetEvent()
        {
            Active = false;
            DownedSentinel = false;
            DownedAetherfall = false;
            EnemyKills = 0;
            sentinelSpawned = false;
            bossSpawned = false;
            spawnTimer = 0;
        }

        private static void SyncWorld()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
