using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GodsOnlyMod.Content.NPCs;
using GodsOnlyMod.Content.Projectiles;
using GodsOnlyMod.Content.Tiles;

namespace GodsOnlyMod.Core
{
    public class OceanBiomeWorldSystem : ModSystem
    {
        public static int VoidStormTime { get; private set; }
        public static int VoidMeteorTime { get; private set; }

        public override void OnWorldLoad()
        {
            VoidStormTime = 0;
            VoidMeteorTime = 0;
        }

        public override void OnWorldUnload()
        {
            VoidStormTime = 0;
            VoidMeteorTime = 0;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(VoidStormTime);
            writer.Write(VoidMeteorTime);
        }

        public override void NetReceive(BinaryReader reader)
        {
            VoidStormTime = Utils.Clamp(reader.ReadInt32(), 0, 60 * 60 * 3);
            VoidMeteorTime = Utils.Clamp(reader.ReadInt32(), 0, 60 * 60 * 3);
        }

        public override void PostWorldGen()
        {
            int surfaceStart = (int)Main.worldSurface + 15;
            int surfaceEnd = (int)Main.rockLayer - 25;
            int rockStart = (int)Main.rockLayer + 70;
            int deepEnd = Main.maxTilesY - 400;
            if (surfaceEnd <= surfaceStart || deepEnd <= rockStart + 180)
                return;

            int[] sides = { 150, Main.maxTilesX - 150 };
            int[] stoneTypes =
            {
                ModContent.TileType<OceanStoneTile>(),
                ModContent.TileType<MarianaStoneTile>(),
                ModContent.TileType<VoidstoneTile>()
            };

            foreach (int side in sides)
            {
                for (int region = 0; region < stoneTypes.Length; region++)
                {
                    for (int vein = 0; vein < 8; vein++)
                    {
                        int x = Utils.Clamp(side + Main.rand.Next(-90, 91), 100, Main.maxTilesX - 100);
                        int y = region == 0
                            ? Utils.Clamp(surfaceStart + Main.rand.Next(0, 60), surfaceStart, surfaceEnd)
                            : region == 1
                                ? Utils.Clamp(rockStart + Main.rand.Next(120, 420), rockStart, deepEnd)
                                : Utils.Clamp(deepEnd - Main.rand.Next(40, 180), rockStart, deepEnd);
                        WorldGen.TileRunner(x, y, Main.rand.Next(12, 21), Main.rand.Next(12, 20), stoneTypes[region], true);
                    }
                }
            }
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (VoidStormTime > 0)
                VoidStormTime--;
            if (VoidMeteorTime > 0)
                VoidMeteorTime--;

            Player target = FindBiomePlayer();
            if (target == null)
                return;

            if (VoidStormTime == 0 && VoidMeteorTime == 0 && Main.GameUpdateCount % 60 == 0 && Main.rand.NextBool(180))
            {
                if (target.GetModPlayer<VoidBiomePlayer>().UndergroundVoidActive)
                    VoidStormTime = 60 * 60 * 2;
                else
                    VoidMeteorTime = 60 * 60;
                SyncWorldData();
            }

            if (VoidMeteorTime > 0 && Main.GameUpdateCount % 75 == 0)
            {
                int x = (int)target.Center.X + Main.rand.Next(-520, 521);
                Vector2 spawn = new Vector2(x, target.Center.Y - 620f);
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(8f, 12f));
                Projectile.NewProjectile(target.GetSource_FromThis(), spawn, velocity,
                    ModContent.ProjectileType<VoidMeteorProjectile>(), 110, 1f, Main.myPlayer);
            }

            if (VoidStormTime > 0 && Main.GameUpdateCount % 300 == 0
                && !target.GetModPlayer<VoidBiomePlayer>().HasVoidDivingSuit
                && !NPC.AnyNPCs(ModContent.NPCType<LivingDarkness>()))
            {
                NPC.NewNPC(target.GetSource_FromThis(), (int)target.Center.X + Main.rand.Next(-420, 421),
                    (int)target.Center.Y - 160, ModContent.NPCType<LivingDarkness>());
            }
        }

        private static Player FindBiomePlayer()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead)
                    continue;

                VoidBiomePlayer biome = player.GetModPlayer<VoidBiomePlayer>();
                if (biome.OceanBelowActive || biome.MarianaTrenchActive || biome.UndergroundVoidActive)
                    return player;
            }

            return null;
        }

        private static void SyncWorldData()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }
}
