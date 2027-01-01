using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Bosses;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Enemies;
using GodsOnlyMod.TerrariaGods.Content.NPCs.Minibosses;

namespace GodsOnlyMod.TerrariaGods.Common.Systems
{
    public class AetherfallSystem : ModSystem
    {
        private const int RequiredWraithDefeats = 6;
        private static bool active;
        private static bool minibossSpawned;
        private static bool minibossDefeated;
        private static bool bossSpawned;
        private static bool completed;
        private static int wraithDefeats;
        private static int spawnTimer;

        public static bool Active => active;
        public static bool Completed => completed;
        public static bool CanStart => !active && !completed;
        public static int WraithDefeats => wraithDefeats;

        public static void TryStart(Player player)
        {
            if (!CanStart || !Main.hardMode || !NPC.downedMoonlord || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            active = true;
            minibossSpawned = false;
            minibossDefeated = false;
            bossSpawned = false;
            wraithDefeats = 0;
            spawnTimer = 0;
            Announce("The Aetherfall begins. Wraiths gather beneath the falling stars.");
            SyncWorld();
        }

        public static void RecordWraithDefeat()
        {
            if (!active || minibossSpawned || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            wraithDefeats = global::System.Math.Min(RequiredWraithDefeats, wraithDefeats + 1);
            if (wraithDefeats >= RequiredWraithDefeats)
            {
                minibossSpawned = true;
                SyncWorld();
                Announce("The Aetherfall Harrier has answered the call!");
                SpawnNearClosestPlayer(ModContent.NPCType<AetherfallHarrier>());
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                SyncWorld();
            }
        }

        public static void RecordHarrierDefeat()
        {
            if (!active || minibossDefeated || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            minibossDefeated = true;
            bossSpawned = false;
            Announce("The Harrier falls, and the Aetherfall Sovereign descends!");
            SyncWorld();
        }

        public static void CompleteEvent()
        {
            if (!active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            active = false;
            completed = true;
            bossSpawned = true;
            Announce("The Aetherfall is over. The stars return to their course.");
            SyncWorld();
        }

        public override void PostUpdateWorld()
        {
            if (!active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (minibossSpawned && !minibossDefeated && !NPC.AnyNPCs(ModContent.NPCType<AetherfallHarrier>()))
                minibossSpawned = false;
            if (minibossDefeated && bossSpawned && !NPC.AnyNPCs(ModContent.NPCType<AetherfallSovereign>()))
                bossSpawned = false;

            if (minibossDefeated && !bossSpawned)
            {
                bossSpawned = true;
                SyncWorld();
                SpawnNearClosestPlayer(ModContent.NPCType<AetherfallSovereign>());
                return;
            }

            if (minibossSpawned || wraithDefeats >= RequiredWraithDefeats)
                return;

            spawnTimer++;
            if (spawnTimer < 300 || NPC.CountNPCS(ModContent.NPCType<AetherfallWraith>()) >= 4)
                return;

            spawnTimer = 0;
            SpawnNearClosestPlayer(ModContent.NPCType<AetherfallWraith>());
        }

        private static void SpawnNearClosestPlayer(int npcType)
        {
            Player target = null;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player candidate = Main.player[i];
                if (candidate.active && !candidate.dead)
                {
                    target = candidate;
                    break;
                }
            }

            if (target == null)
                return;

            int tileX = (int)(target.Center.X / 16f) + Main.rand.Next(-32, 33);
            int tileY = (int)(target.Center.Y / 16f) - Main.rand.Next(12, 21);
            tileX = Utils.Clamp(tileX, 10, Main.maxTilesX - 10);
            tileY = Utils.Clamp(tileY, 10, Main.maxTilesY - 10);
            int index = NPC.NewNPC(new EntitySource_Misc("Aetherfall"), tileX * 16, tileY * 16, npcType);
            if (index >= 0 && index < Main.maxNPCs)
                Main.npc[index].netUpdate = true;
        }

        private static void Announce(string message)
        {
            if (Main.netMode != NetmodeID.Server)
                Main.NewText(message, new Color(190, 140, 255));
            else
                Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromLiteral(message), new Color(190, 140, 255));
        }

        private static void SyncWorld()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void ClearWorld()
        {
            active = false;
            minibossSpawned = false;
            minibossDefeated = false;
            bossSpawned = false;
            completed = false;
            wraithDefeats = 0;
            spawnTimer = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["aetherfallActive"] = active;
            tag["aetherfallCompleted"] = completed;
            tag["aetherfallWraithDefeats"] = wraithDefeats;
            tag["aetherfallMinibossSpawned"] = minibossSpawned;
            tag["aetherfallMinibossDefeated"] = minibossDefeated;
            tag["aetherfallBossSpawned"] = bossSpawned;
            tag["aetherfallSpawnTimer"] = spawnTimer;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            active = tag.GetBool("aetherfallActive");
            completed = tag.GetBool("aetherfallCompleted");
            wraithDefeats = Utils.Clamp(tag.GetInt("aetherfallWraithDefeats"), 0, RequiredWraithDefeats);
            minibossSpawned = tag.GetBool("aetherfallMinibossSpawned");
            minibossDefeated = tag.GetBool("aetherfallMinibossDefeated");
            bossSpawned = tag.GetBool("aetherfallBossSpawned");
            spawnTimer = Utils.Clamp(tag.GetInt("aetherfallSpawnTimer"), 0, 300);
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(active);
            writer.Write(completed);
            writer.Write((byte)wraithDefeats);
            writer.Write(minibossSpawned);
            writer.Write(minibossDefeated);
            writer.Write(bossSpawned);
            writer.Write((short)spawnTimer);
        }

        public override void NetReceive(BinaryReader reader)
        {
            active = reader.ReadBoolean();
            completed = reader.ReadBoolean();
            wraithDefeats = reader.ReadByte();
            minibossSpawned = reader.ReadBoolean();
            minibossDefeated = reader.ReadBoolean();
            bossSpawned = reader.ReadBoolean();
            spawnTimer = reader.ReadInt16();
        }
    }
}


