using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public class InterceptorGhost : GhostBase
    {
        int simDepth;

        public InterceptorGhost(Point start, TileMap map, int simDepth = 6) : base(start, map)
        {
            this.simDepth = simDepth;
            DrawColor = Color.CornflowerBlue;
        }

        protected override Point GetChaseTarget(Player player, List<GhostBase> others)
        {
            var dir = DirHelper.ToPoint(player.CurrentDir);
            for (int k = 1; k <= simDepth; k++)
            {
                var future = new Point(player.Tile.X + dir.X * k, player.Tile.Y + dir.Y * k);
                if (!map.IsInside(future.X, future.Y) || map.IsWall(future.X, future.Y)) break;
                var pathToFuture = AStar.FindPath(map, this.Tile, future);
                var pathPlayer = AStar.FindPath(map, player.Tile, future);
                int ghostSteps = pathToFuture.Count;
                int playerSteps = pathPlayer.Count;
                if (ghostSteps <= playerSteps)
                {
                    return future;
                }
            }
            return player.Tile;
        }
    }
}
