using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public enum Direction { None, Up, Down, Left, Right }

    public static class DirHelper
    {
        public static Point ToPoint(Direction d)
        {
            return d == Direction.Up ? new Point(0, -1)
                 : d == Direction.Down ? new Point(0, 1)
                 : d == Direction.Left ? new Point(-1, 0)
                 : d == Direction.Right ? new Point(1, 0)
                 : new Point(0, 0);
        }

        public static Vector2 ToVector(Direction d)
        {
            var p = ToPoint(d);
            return new Vector2(p.X, p.Y);
        }
    }
}
