using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PACMAN
{
    public class Player
    {
        public Point Tile;
        public Vector2 Position; 
        public Direction CurrentDir = Direction.None;
        public Direction DesiredDir = Direction.None;
        public float Speed = 80f; 

        TileMap map;

        public Player(Point startTile, TileMap map)
        {
            this.map = map;
            Tile = startTile;
            Position = new Vector2(Tile.X * map.TileSize, Tile.Y * map.TileSize);
        }

        public void Update(GameTime gameTime, KeyboardState kb)
        {
            if (kb.IsKeyDown(Keys.Up)) DesiredDir = Direction.Up;
            if (kb.IsKeyDown(Keys.Down)) DesiredDir = Direction.Down;
            if (kb.IsKeyDown(Keys.Left)) DesiredDir = Direction.Left;
            if (kb.IsKeyDown(Keys.Right)) DesiredDir = Direction.Right;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (AtTileCenter())
            {
                if (DesiredDir != Direction.None)
                {
                    var pt = Tile + DirHelper.ToPoint(DesiredDir);
                    if (!map.IsWall(pt.X, pt.Y)) CurrentDir = DesiredDir;
                }
                var nextTile = Tile + DirHelper.ToPoint(CurrentDir);
                if (CurrentDir != Direction.None && map.IsWall(nextTile.X, nextTile.Y))
                {
                    CurrentDir = Direction.None;
                }
            }

            if (CurrentDir != Direction.None)
            {
                var move = DirHelper.ToVector(CurrentDir) * Speed * elapsed;
                Position += move;

                var targetTile = Tile + DirHelper.ToPoint(CurrentDir);
                var targetPixel = new Vector2(targetTile.X * map.TileSize, targetTile.Y * map.TileSize);
                if (Vector2.Distance(Position, targetPixel) < 2f)
                {
                    Tile = targetTile;
                    Position = targetPixel;
                }
            }
        }

        public bool AtTileCenter()
        {
            return Math.Abs(Position.X - Tile.X * map.TileSize) < 0.1f &&
                   Math.Abs(Position.Y - Tile.Y * map.TileSize) < 0.1f;
        }
    }
}
