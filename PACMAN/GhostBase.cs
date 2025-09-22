using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace PACMAN
{
    public enum GhostState { Scatter, Chase, Frightened, Eaten }

    public abstract class GhostBase
    {
        public Point Tile;
        public Vector2 Position;

        public float Speed = 60f;

        public GhostState State = GhostState.Chase;

        public float RecalcInterval { get; set; } = 0.5f; 

        protected TileMap map;
        protected List<Point> path = new List<Point>();

        protected float recalcTimer = 0f;
        protected static Random rnd = new Random();

        public Color DrawColor = Color.Red;

        protected Point spawnTile;
        protected float frightenedTimer = 0f;

        public GhostBase(Point start, TileMap map)
        {
            this.map = map;
            Tile = start;
            Position = new Vector2(Tile.X * map.TileSize, Tile.Y * map.TileSize);
            spawnTile = start;
        }

        public virtual void Update(GameTime gameTime, Player player, List<GhostBase> others)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (State == GhostState.Frightened)
            {
                frightenedTimer -= elapsed;
                if (frightenedTimer <= 0) State = GhostState.Chase;
            }

            recalcTimer -= elapsed;

            if (State == GhostState.Eaten)
            {
                if (recalcTimer <= 0f)
                {
                    path = AStar.FindPath(map, Tile, spawnTile);
                    recalcTimer = RecalcInterval;
                }
            }
            else if (State == GhostState.Frightened)
            {
                if (recalcTimer <= 0f)
                {
                    var neighbors = GetAvailableNeighbors(Tile);
                    if (neighbors.Count > 0)
                        path = new List<Point> { neighbors[rnd.Next(neighbors.Count)] };
                    else
                        path.Clear();

                    recalcTimer = RecalcInterval;
                }
            }
            else
            {
                if (recalcTimer <= 0f)
                {
                    Point target = (State == GhostState.Chase)
                        ? GetChaseTarget(player, others)
                        : GetScatterTarget();

                    path = AStar.FindPath(map, Tile, target);
                    recalcTimer = RecalcInterval;
                }
            }

            FollowPath(elapsed);
        }

        protected void FollowPath(float elapsed)
        {
            if (path == null || path.Count == 0) return;

            var next = path[0];
            var targetPixel = new Vector2(next.X * map.TileSize, next.Y * map.TileSize);
            var dir = targetPixel - Position;

            if (dir.Length() > 0.01f)
            {
                dir.Normalize();
                Position += dir * Speed * elapsed;

                if (Vector2.Distance(Position, targetPixel) < 2f)
                {
                    Tile = next;
                    Position = targetPixel;
                    path.RemoveAt(0);
                }
            }
            else
            {
                Tile = next;
                Position = targetPixel;
                path.RemoveAt(0);
            }
        }

        protected List<Point> GetAvailableNeighbors(Point p)
        {
            var list = new List<Point>();
            foreach (var nb in new[]
            {
                new Point(p.X + 1, p.Y),
                new Point(p.X - 1, p.Y),
                new Point(p.X, p.Y + 1),
                new Point(p.X, p.Y - 1)
            })
            {
                if (!map.IsWall(nb.X, nb.Y)) list.Add(nb);
            }
            return list;
        }

        public void SetFrightened(float seconds)
        {
            if (State != GhostState.Eaten)
            {
                State = GhostState.Frightened;
                frightenedTimer = seconds;
            }
        }

        public void SetEaten()
        {
            State = GhostState.Eaten;
        }

        public void ResetToSpawn()
        {
            Tile = spawnTile;
            Position = new Vector2(Tile.X * map.TileSize, Tile.Y * map.TileSize);
            State = GhostState.Chase;
            path.Clear();
            recalcTimer = 0f;
        }

        protected virtual Point GetScatterTarget()
        {
            return new Point(1, 1);
        }

        protected abstract Point GetChaseTarget(Player player, List<GhostBase> others);
    }
}
