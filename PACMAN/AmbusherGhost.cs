using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public class AmbusherGhost : GhostBase
    {
        int predictionDepth;

        public AmbusherGhost(Point start, TileMap map, int predictionDepth = 4) : base(start, map)
        {
            this.predictionDepth = predictionDepth;
            DrawColor = Color.Orange;
        }

        protected override Point GetChaseTarget(Player player, System.Collections.Generic.List<GhostBase> others)
        {
            var dirPoint = DirHelper.ToPoint(player.CurrentDir);
            Point target = new Point(player.Tile.X + dirPoint.X * predictionDepth,
                                     player.Tile.Y + dirPoint.Y * predictionDepth);

            if (!map.IsInside(target.X, target.Y) || map.IsWall(target.X, target.Y))
            {

                for (int s = predictionDepth; s >= 0; s--)
                {
                    target = new Point(player.Tile.X + dirPoint.X * s, player.Tile.Y + dirPoint.Y * s);
                    if (map.IsInside(target.X, target.Y) && !map.IsWall(target.X, target.Y)) break;
                }
            }
            target.X = Math.Clamp(target.X, 0, map.Width - 1);
            target.Y = Math.Clamp(target.Y, 0, map.Height - 1);
            return target;
        }
    }
}
