using System.IO;
using Terraria;
using Terraria.ModLoader;
using GodsOnlyMod.Core;
using GodsOnlyMod.TerrariaGods.Common.Systems;

namespace GodsOnlyMod
{
	public class GodsOnlyMod : Mod
	{
		public static ModKeybind VeinMineKey { get; private set; }
		public static ModKeybind OverdriveKey { get; private set; }

		public override void Load()
		{
			VeinMineKey = KeybindLoader.RegisterKeybind(this, "VeinMine", "LeftAlt");
			OverdriveKey = KeybindLoader.RegisterKeybind(this, "VoidSurge", "F");
		}

		public override void Unload()
		{
			VeinMineKey = null;
			OverdriveKey = null;
		}

		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			byte messageType = reader.ReadByte();
			if (messageType == 2)
			{
				if (Main.netMode != Terraria.ID.NetmodeID.Server || whoAmI < 0 || whoAmI >= Main.maxPlayers || !Main.player[whoAmI].active)
					return;

				AetherfallSystem.TryStart(Main.player[whoAmI]);
				return;
			}

			if (messageType != 1)
				return;

			int playerIndex = reader.ReadByte();
			if (playerIndex >= Main.maxPlayers || (Main.netMode == Terraria.ID.NetmodeID.Server && playerIndex != whoAmI))
				return;

			GodsOnlyDrivePlayer drive = Main.player[playerIndex].GetModPlayer<GodsOnlyDrivePlayer>();
			drive.ReceiveDriveState(reader);
			if (Main.netMode == Terraria.ID.NetmodeID.Server)
				drive.SendDrivePacket(-1, whoAmI);
		}
	}
}
