using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.Content.Items;
using GodsOnlyMod.Content.NPCs;

namespace GodsOnlyMod.Core
{
    public class VoidforgedTriarchySystem : ModSystem
    {
        public const int Idle = 0;
        public const int SoloPhase = 1;
        public const int TrioPhase = 2;
        public const int ReforgedPhase = 3;
        public const int Complete = 4;
        public static int Stage { get; private set; }
        public static bool DownedTriarchy { get; private set; }
        private static int defeatedMachines;

        public override void OnWorldLoad()
        {
            Stage = Idle;
            DownedTriarchy = false;
            defeatedMachines = 0;
        }

        public override void OnWorldUnload()
        {
            Stage = Idle;
            DownedTriarchy = false;
            defeatedMachines = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (DownedTriarchy)
                tag["DownedVoidforgedTriarchy"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DownedTriarchy = tag.ContainsKey("DownedVoidforgedTriarchy") && tag.GetBool("DownedVoidforgedTriarchy");
            Stage = Idle;
            defeatedMachines = 0;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(DownedTriarchy);
            writer.Write((byte)Stage);
            writer.Write((byte)defeatedMachines);
        }

        public override void NetReceive(BinaryReader reader)
        {
            DownedTriarchy = reader.ReadBoolean();
            Stage = reader.ReadByte();
            defeatedMachines = reader.ReadByte();
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Stage == Idle || Stage == Complete)
                return;

            if (!NPC.AnyNPCs(ModContent.NPCType<VoidforgedAxiom>())
                && !NPC.AnyNPCs(ModContent.NPCType<VoidforgedVantor>())
                && !NPC.AnyNPCs(ModContent.NPCType<VoidforgedSeraphel>()))
            {
                Stage = Idle;
                defeatedMachines = 0;
                SyncWorld();
            }
        }

        public static bool BeginEncounter(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Stage != Idle || DownedTriarchy)
                return false;

            Stage = SoloPhase;
            defeatedMachines = 0;
            NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<VoidforgedAxiom>());
            SyncWorld();
            return true;
        }

        public static void BeginTrioPhase(NPC axiom)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Stage != SoloPhase)
                return;

            Stage = TrioPhase;
            defeatedMachines = 0;
            axiom.life = System.Math.Max(1, axiom.lifeMax / 2);
            axiom.netUpdate = true;
            SpawnMachine(axiom, ModContent.NPCType<VoidforgedVantor>(), new Vector2(460f, -100f), 0.5f);
            SpawnMachine(axiom, ModContent.NPCType<VoidforgedSeraphel>(), new Vector2(-460f, -100f), 0.5f);
            SyncWorld();
        }

        public static void RecordMachineDefeat(NPC defeated)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || (Stage != TrioPhase && Stage != ReforgedPhase))
                return;

            int machineIndex = GetMachineIndex(defeated.type);
            if (machineIndex < 0)
                return;

            defeatedMachines |= 1 << machineIndex;
            if (defeatedMachines != 0b111)
                return;

            defeatedMachines = 0;
            if (Stage == TrioPhase)
            {
                Stage = ReforgedPhase;
                SpawnMachine(defeated, ModContent.NPCType<VoidforgedAxiom>(), new Vector2(0f, -260f), 0.705f);
                SpawnMachine(defeated, ModContent.NPCType<VoidforgedVantor>(), new Vector2(470f, 20f), 0.705f);
                SpawnMachine(defeated, ModContent.NPCType<VoidforgedSeraphel>(), new Vector2(-470f, 20f), 0.705f);
            }
            else
            {
                Stage = Complete;
                DownedTriarchy = true;
                DropVictoryLoot(defeated);
            }

            SyncWorld();
        }

        private static int GetMachineIndex(int npcType)
        {
            if (npcType == ModContent.NPCType<VoidforgedAxiom>())
                return 0;
            if (npcType == ModContent.NPCType<VoidforgedVantor>())
                return 1;
            if (npcType == ModContent.NPCType<VoidforgedSeraphel>())
                return 2;
            return -1;
        }

        private static void SpawnMachine(NPC source, int npcType, Vector2 offset, float lifeRatio)
        {
            int x = (int)(source.Center.X + offset.X - 100f);
            int y = (int)(source.Center.Y + offset.Y - 100f);
            int index = NPC.NewNPC(source.GetSource_FromAI(), x, y, npcType);
            if (index < 0 || index >= Main.maxNPCs)
                return;

            NPC machine = Main.npc[index];
            machine.life = System.Math.Max(1, (int)(machine.lifeMax * lifeRatio));
            machine.netUpdate = true;
        }

        private static void DropVictoryLoot(NPC source)
        {
            int core = Item.NewItem(source.GetSource_Loot(), source.Hitbox, ModContent.ItemType<VoidforgedCore>(), Main.rand.Next(28, 37));
            if (core >= 0 && core < Main.maxItems && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, number: core);

            int fragment = Item.NewItem(source.GetSource_Loot(), source.Hitbox, ItemID.FragmentSolar, 20);
            if (fragment >= 0 && fragment < Main.maxItems && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, number: fragment);
        }

        private static void SyncWorld()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
