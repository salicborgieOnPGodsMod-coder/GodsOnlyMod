using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class MeridianPrismEventSystem : ModSystem
    {
        public const int ShieldKillRequirement = 200;

        public static bool Active { get; private set; }
        public static int GuardianKills { get; private set; }
        public static bool DownedMeridianPrism { get; private set; }

        public static void BeginEvent()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Active = true;
            GuardianKills = 0;
            SyncWorldData();
        }

        public static void RegisterGuardianKill()
        {
            if (!Active || GuardianKills >= ShieldKillRequirement || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            GuardianKills++;
            if (GuardianKills == ShieldKillRequirement || GuardianKills % 5 == 0)
                SyncWorldData();
        }

        public static void CompleteEvent()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Active = false;
            GuardianKills = ShieldKillRequirement;
            DownedMeridianPrism = true;
            SyncWorldData();
        }

        public override void OnWorldLoad()
        {
            Active = false;
            GuardianKills = 0;
            DownedMeridianPrism = false;
        }

        public override void OnWorldUnload()
        {
            Active = false;
            GuardianKills = 0;
            DownedMeridianPrism = false;
        }

        public override void SaveWorldData(Terraria.ModLoader.IO.TagCompound tag)
        {
            if (Active)
                tag["MeridianPrismActive"] = true;
            if (GuardianKills > 0)
                tag["MeridianGuardianKills"] = GuardianKills;
            if (DownedMeridianPrism)
                tag["DownedMeridianPrism"] = true;
        }

        public override void LoadWorldData(Terraria.ModLoader.IO.TagCompound tag)
        {
            Active = tag.ContainsKey("MeridianPrismActive") && tag.GetBool("MeridianPrismActive");
            GuardianKills = tag.ContainsKey("MeridianGuardianKills") ? tag.GetInt("MeridianGuardianKills") : 0;
            GuardianKills = Utils.Clamp(GuardianKills, 0, ShieldKillRequirement);
            DownedMeridianPrism = tag.ContainsKey("DownedMeridianPrism") && tag.GetBool("DownedMeridianPrism");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Active);
            writer.Write((short)GuardianKills);
            writer.Write(DownedMeridianPrism);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Active = reader.ReadBoolean();
            GuardianKills = Utils.Clamp((int)reader.ReadInt16(), 0, ShieldKillRequirement);
            DownedMeridianPrism = reader.ReadBoolean();
        }

        public override void PostUpdateWorld()
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 30 != 0)
                return;

            Player target = FindActivePlayer();
            if (target == null)
                return;

            if (!NPC.AnyNPCs(ModContent.NPCType<MeridianPrism>()))
                SpawnNpc(target, ModContent.NPCType<MeridianPrism>(), 0, -240);

            if (GuardianKills >= ShieldKillRequirement)
                return;

            foreach (int guardianType in GetGuardianTypes())
            {
                if (!NPC.AnyNPCs(guardianType))
                    SpawnNpc(target, guardianType, Main.rand.Next(-620, 621), Main.rand.Next(-420, 181));
            }
        }

        private static Player FindActivePlayer()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && !player.dead)
                    return player;
            }

            return null;
        }

        private static int[] GetGuardianTypes()
        {
            return new[]
            {
                ModContent.NPCType<PrismCinderWarden>(),
                ModContent.NPCType<PrismRiftDarter>(),
                ModContent.NPCType<PrismShardMason>(),
                ModContent.NPCType<PrismSiphon>(),
                ModContent.NPCType<PrismVeilstalker>(),
                ModContent.NPCType<PrismAetherKite>(),
                ModContent.NPCType<PrismRedlineSentinel>()
            };
        }

        private static void SpawnNpc(Player player, int type, int offsetX, int offsetY)
        {
            int x = Utils.Clamp((int)(player.Center.X + offsetX), 80, Main.maxTilesX * 16 - 80);
            int y = Utils.Clamp((int)(player.Center.Y + offsetY), 80, Main.maxTilesY * 16 - 80);
            NPC.NewNPC(player.GetSource_FromThis(), x, y, type);
        }

        private static void SyncWorldData()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
