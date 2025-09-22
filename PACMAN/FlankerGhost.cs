using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PACMAN
{
    public class FlankerGhost : GhostBase
    {
        int predictionDepth;
        int sideBias; 

        public FlankerGhost(Point start, TileMap map, int predictionDepth = 4, int sideBias = 1) : base(start, map)
        {
            this.predictionDepth = Math.Max(2, predictionDepth);
            this.sideBias = Math.Sign(sideBias) == 0 ? 1 : Math.Sign(sideBias);
            DrawColor = Color.LimeGreen;
        }

        protected override Point GetChaseTarget(Player player, List<GhostBase> others)
        {
           
            GhostBase anchor = null;
            int best = int.MaxValue;
            foreach (var g in others)
            {
                if (g == this) continue;
                int d = Math.Abs(g.Tile.X - player.Tile.X) + Math.Abs(g.Tile.Y - player.Tile.Y);
                if (d < best) { best = d; anchor = g; }
            }

            
            if (anchor != null)
            {
                
                Point mirrored = new Point(2 * anchor.Tile.X - player.Tile.X, 2 * anchor.Tile.Y - player.Tile.Y);
               
                var forward = DirHelper.ToPoint(player.CurrentDir);
                var side = (player.CurrentDir == Direction.Up || player.CurrentDir == Direction.Down)
                           ? new Point(sideBias, 0) : new Point(0, sideBias);
                Point target = new Point(mirrored.X + side.X, mirrored.Y + side.Y);

                ClampAndUnwall(ref target);
                return AvoidCrowd(target, others);
            }

            var dir = DirHelper.ToPoint(player.CurrentDir);
            Point ambush = new Point(player.Tile.X + dir.X * predictionDepth,
                                     player.Tile.Y + dir.Y * predictionDepth);

            var side2 = (player.CurrentDir == Direction.Up || player.CurrentDir == Direction.Down)
                        ? new Point(sideBias * 2, 0) : new Point(0, sideBias * 2);

            Point targetSolo = new Point(ambush.X + side2.X, ambush.Y + side2.Y);
            ClampAndUnwall(ref targetSolo);
            return AvoidCrowd(targetSolo, others);
        }

        void ClampAndUnwall(ref Point p)
        {
            p.X = Math.Clamp(p.X, 0, map.Width - 1);
            p.Y = Math.Clamp(p.Y, 0, map.Height - 1);

            if (map.IsWall(p.X, p.Y))
            {
                var center = new Point(map.Width / 2, map.Height / 2);
                var dx = Math.Sign(center.X - p.X);
                var dy = Math.Sign(center.Y - p.Y);
                for (int i = 0; i < 6 && map.IsWall(p.X, p.Y); i++)
                {
                    if (!map.IsWall(p.X + dx, p.Y)) p = new Point(p.X + dx, p.Y);
                    else if (!map.IsWall(p.X, p.Y + dy)) p = new Point(p.X, p.Y + dy);
                    else break;
                }
            }
        }

        Point AvoidCrowd(Point target, List<GhostBase> others)
        {
            int penaltyRadius = 2;
            int bestScore = int.MinValue;
            Point best = target;

            var candidates = new List<Point> {
                target,
                new Point(target.X+1, target.Y), new Point(target.X-1, target.Y),
                new Point(target.X, target.Y+1), new Point(target.X, target.Y-1)
            };

            foreach (var c in candidates)
            {
                if (!map.IsInside(c.X, c.Y) || map.IsWall(c.X, c.Y)) continue;

                int score = -(Math.Abs(c.X - target.X) + Math.Abs(c.Y - target.Y));

                foreach (var o in others)
                {
                    if (o == this) continue;
                    int d = Math.Abs(o.Tile.X - c.X) + Math.Abs(o.Tile.Y - c.Y);
                    if (d <= penaltyRadius) score -= (penaltyRadius - d + 1);
                }

                if (score > bestScore) { bestScore = score; best = c; }
            }

            return best;
        }
    }
}
