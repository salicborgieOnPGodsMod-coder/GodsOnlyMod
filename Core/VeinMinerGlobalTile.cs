using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace GodsOnlyMod.Core
{
    public class VeinMinerGlobalTile : GlobalTile
    {
        private static bool miningVein;

        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (miningVein
                || Main.netMode != NetmodeID.SinglePlayer
                || !Main.LocalPlayer.active
                || global::GodsOnlyMod.GodsOnlyMod.VeinMineKey == null
                || !global::GodsOnlyMod.GodsOnlyMod.VeinMineKey.Current
                || !TileID.Sets.Ore[type])
                return;

            Queue<Point> pending = new Queue<Point>();
            HashSet<Point> visited = new HashSet<Point>();
            pending.Enqueue(new Point(i, j));
            miningVein = true;
            int mined = 0;

            try
            {
                while (pending.Count > 0 && mined < 120)
                {
                    Point current = pending.Dequeue();
                    if (!visited.Add(current)
                        || !WorldGen.InWorld(current.X, current.Y, 1)
                        || Vector2.DistanceSquared(new Vector2(i, j), new Vector2(current.X, current.Y)) > 144f)
                        continue;

                    Tile tile = Main.tile[current.X, current.Y];
                    if (!tile.HasTile || tile.TileType != type)
                        continue;

                    WorldGen.KillTile(current.X, current.Y, noItem: false);
                    mined++;
                    for (int offsetX = -1; offsetX <= 1; offsetX++)
                    {
                        for (int offsetY = -1; offsetY <= 1; offsetY++)
                        {
                            if (offsetX != 0 || offsetY != 0)
                                pending.Enqueue(new Point(current.X + offsetX, current.Y + offsetY));
                        }
                    }
                }
            }
            finally
            {
                miningVein = false;
            }
        }
    }
}
