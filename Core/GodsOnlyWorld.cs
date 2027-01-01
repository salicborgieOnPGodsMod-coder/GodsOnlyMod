using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Core
{
	public class GodsOnlyWorld : ModSystem
	{
		public static bool DownedHollowSovereign { get; set; }
		public static bool DownedRedlineTitan { get; set; }
		public static bool DownedStarforgedWorm { get; set; }
		public static bool DownedTumiriz { get; set; }
		public static bool DownedTomiris { get; set; }
		public static bool DownedThumatoz { get; set; }
		public static bool DownedThariz { get; set; }
		public static bool LegendaryWorld { get; set; }
		public static bool SkyOresSpawned { get; set; }

		public override void OnWorldLoad()
		{
			DownedHollowSovereign = false;
			DownedRedlineTitan = false;
			DownedStarforgedWorm = false;
			DownedTumiriz = false;
			DownedTomiris = false;
			DownedThumatoz = false;
			DownedThariz = false;
			LegendaryWorld = false;
			SkyOresSpawned = false;
		}

		public override void OnWorldUnload()
		{
			DownedHollowSovereign = false;
			DownedRedlineTitan = false;
			DownedStarforgedWorm = false;
			DownedTumiriz = false;
			DownedTomiris = false;
			DownedThumatoz = false;
			DownedThariz = false;
			LegendaryWorld = false;
			SkyOresSpawned = false;
		}

		public override void PostWorldGen()
		{
			LegendaryWorld = ModContent.GetInstance<GodsOnlyWorldGenConfig>().LegendaryMode;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (DownedHollowSovereign)
				tag["DownedHollowSovereign"] = true;
			if (DownedRedlineTitan)
				tag["DownedRedlineTitan"] = true;
			if (DownedStarforgedWorm)
				tag["DownedStarforgedWorm"] = true;
			if (DownedTumiriz)
				tag["DownedTumiriz"] = true;
			if (DownedTomiris)
				tag["DownedTomiris"] = true;
			if (DownedThumatoz)
				tag["DownedThumatoz"] = true;
			if (DownedThariz)
				tag["DownedThariz"] = true;
			if (LegendaryWorld)
				tag["LegendaryWorld"] = true;
			if (SkyOresSpawned)
				tag["SkyOresSpawned"] = true;
		}

		public override void LoadWorldData(TagCompound tag)
		{
			DownedHollowSovereign = tag.ContainsKey("DownedHollowSovereign") && tag.GetBool("DownedHollowSovereign");
			DownedRedlineTitan = tag.ContainsKey("DownedRedlineTitan") && tag.GetBool("DownedRedlineTitan");
			DownedStarforgedWorm = tag.ContainsKey("DownedStarforgedWorm") && tag.GetBool("DownedStarforgedWorm");
			DownedTumiriz = tag.ContainsKey("DownedTumiriz") && tag.GetBool("DownedTumiriz");
			DownedTomiris = tag.ContainsKey("DownedTomiris") && tag.GetBool("DownedTomiris");
			DownedThumatoz = tag.ContainsKey("DownedThumatoz") && tag.GetBool("DownedThumatoz");
			DownedThariz = tag.ContainsKey("DownedThariz") && tag.GetBool("DownedThariz");
			LegendaryWorld = tag.ContainsKey("LegendaryWorld") && tag.GetBool("LegendaryWorld");
			SkyOresSpawned = tag.ContainsKey("SkyOresSpawned") && tag.GetBool("SkyOresSpawned");
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write(DownedHollowSovereign);
			writer.Write(DownedRedlineTitan);
			writer.Write(DownedStarforgedWorm);
			writer.Write(DownedTumiriz);
			writer.Write(DownedTomiris);
			writer.Write(DownedThumatoz);
			writer.Write(DownedThariz);
			writer.Write(LegendaryWorld);
			writer.Write(SkyOresSpawned);
		}

		public override void NetReceive(BinaryReader reader)
		{
			DownedHollowSovereign = reader.ReadBoolean();
			DownedRedlineTitan = reader.ReadBoolean();
			DownedStarforgedWorm = reader.ReadBoolean();
			DownedTumiriz = reader.ReadBoolean();
			DownedTomiris = reader.ReadBoolean();
			DownedThumatoz = reader.ReadBoolean();
			DownedThariz = reader.ReadBoolean();
			LegendaryWorld = reader.ReadBoolean();
			SkyOresSpawned = reader.ReadBoolean();
		}

		public override void PostUpdateWorld()
		{
			if (!NPC.downedMoonlord || SkyOresSpawned || Main.netMode == NetmodeID.MultiplayerClient)
				return;

			int beaconType = ModContent.TileType<SkyholdBeaconTile>();
			int stoneType = ModContent.TileType<SkyholdStoneTile>();
			int aetheriumType = ModContent.TileType<AetheriumOreTile>();
			int luminiteType = ModContent.TileType<SkyLuminiteDepositTile>();
			int skyLimit = (int)Main.worldSurface;

			for (int x = 10; x < Main.maxTilesX - 10; x++)
			{
				for (int y = 10; y < skyLimit; y++)
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile || tile.TileType != beaconType)
						continue;

					PlaceSkyOreVeins(x, y, stoneType, aetheriumType, 24);
					PlaceSkyOreVeins(x, y, stoneType, luminiteType, 16);
					if (Main.netMode == NetmodeID.Server)
						NetMessage.SendTileSquare(-1, x, y, 48);
				}
			}

			SkyOresSpawned = true;
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.WorldData);
		}

		private static void PlaceSkyOreVeins(int centerX, int centerY, int stoneType, int oreType, int attempts)
		{
			for (int vein = 0; vein < attempts; vein++)
			{
				int x = centerX + Main.rand.Next(-18, 19);
				int y = centerY + Main.rand.Next(-8, 9);
				int radius = Main.rand.Next(1, 3);
				for (int offsetX = -radius; offsetX <= radius; offsetX++)
				{
					for (int offsetY = -radius; offsetY <= radius; offsetY++)
					{
						if (offsetX * offsetX + offsetY * offsetY > radius * radius + 1)
							continue;

						int tileX = x + offsetX;
						int tileY = y + offsetY;
						Tile tile = Main.tile[tileX, tileY];
						if (!tile.HasTile || tile.TileType != stoneType)
							continue;

						tile.TileType = (ushort)oreType;
						WorldGen.SquareTileFrame(tileX, tileY);
					}
				}
			}
		}
	}
}
