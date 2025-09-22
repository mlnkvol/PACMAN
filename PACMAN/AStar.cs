using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public static class AStar
    {
        class Node
        {
            public Point Pos;
            public int G;
            public int H;
            public int F => G + H;
            public Node Parent;
            public Node(Point p) { Pos = p; Parent = null; G = 0; H = 0; }
        }

        public static List<Point> FindPath(TileMap map, Point start, Point goal)
        {
            var open = new List<Node>();
            var closed = new HashSet<Point>();
            var startNode = new Node(start) { G = 0, H = Heuristic(start, goal) };
            open.Add(startNode);

            while (open.Count > 0)
            {
                open = open.OrderBy(n => n.F).ThenBy(n => n.H).ToList();
                var cur = open[0];
                open.RemoveAt(0);

                if (cur.Pos == goal)
                {
                    var path = new List<Point>();
                    var n = cur;
                    while (n != null)
                    {
                        path.Add(n.Pos);
                        n = n.Parent;
                    }
                    path.Reverse();

                    if (path.Count > 0) path.RemoveAt(0);
                    return path;
                }

                closed.Add(cur.Pos);

                foreach (var nb in Neighbors(cur.Pos))
                {
                    if (!map.IsInside(nb.X, nb.Y) || map.IsWall(nb.X, nb.Y)) continue;
                    if (closed.Contains(nb)) continue;

                    int tentativeG = cur.G + 1;
                    var existing = open.FirstOrDefault(x => x.Pos == nb);
                    if (existing == null)
                    {
                        var node = new Node(nb) { G = tentativeG, H = Heuristic(nb, goal), Parent = cur };
                        open.Add(node);
                    }
                    else if (tentativeG < existing.G)
                    {
                        existing.G = tentativeG;
                        existing.Parent = cur;
                    }
                }
            }

            return new List<Point>();
        }

        static IEnumerable<Point> Neighbors(Point p)
        {
            yield return new Point(p.X + 1, p.Y);
            yield return new Point(p.X - 1, p.Y);
            yield return new Point(p.X, p.Y + 1);
            yield return new Point(p.X, p.Y - 1);
        }

        static int Heuristic(Point a, Point b)
        {
            return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        }
    }
}
