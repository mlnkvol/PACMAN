using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public class HeatmapGhost : GhostBase
    {
        static Random rnd = new Random();
        public HeatmapGhost(Point start, TileMap map) : base(start, map)
        {
            DrawColor = Color.Purple;
        }

        protected override Point GetChaseTarget(Player player, System.Collections.Generic.List<GhostBase> others)
        {
            Point best = player.Tile;
            float bestScore = float.NegativeInfinity;

            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.IsWall(x, y)) continue;
                    int pelletsNearby = CountPelletsNear(x, y, 3);
                    float distToPlayer = Math.Abs(x - player.Tile.X) + Math.Abs(y - player.Tile.Y);
                    float distToMe = Math.Abs(x - Tile.X) + Math.Abs(y - Tile.Y);
                    float score = pelletsNearby * 6f - distToPlayer + (distToMe < distToPlayer ? 2.0f : 0f) + (float)(rnd.NextDouble() * 0.5);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = new Point(x, y);
                    }
                }
            }
            return best;
        }

        int CountPelletsNear(int cx, int cy, int radius)
        {
            int c = 0;
            for (int x = Math.Max(0, cx - radius); x <= Math.Min(map.Width - 1, cx + radius); x++)
                for (int y = Math.Max(0, cy - radius); y <= Math.Min(map.Height - 1, cy + radius); y++)
                    if (map.HasPellet(x, y) || map.HasPowerPellet(x, y)) c++;
            return c;
        }
    }
}
