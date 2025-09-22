using System;
using System.Linq;

namespace PACMAN
{
    public class TileMap
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int TileSize { get; private set; } = 20;
        public int[,] Tiles { get; private set; }

        public TileMap(string[] asciiMap, int tileSize = 20)
        {
            if (asciiMap == null || asciiMap.Length == 0)
                throw new ArgumentException("asciiMap must contain at least one row.", nameof(asciiMap));

            TileSize = tileSize;
            Height = asciiMap.Length;
            Width = asciiMap.Max(r => r?.Length ?? 0);

            Tiles = new int[Width, Height];

            for (int y = 0; y < Height; y++)
            {
                var row = asciiMap[y] ?? string.Empty;
                int rowLen = row.Length;

                for (int x = 0; x < Width; x++)
                {
                    char c = x < rowLen ? row[x] : ' ';

                    int t =
                        (c == '0' || c == '#') ? 0 : 
                        (c == '.') ? 2 : 
                        (c == 'o' || c == 'O') ? 3 : 
                        1;                           

                    Tiles[x, y] = t;
                }
            }
        }

        public bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public bool IsWall(int x, int y)
        {
            if (!IsInside(x, y)) return true;
            return Tiles[x, y] == 0;
        }

        public bool HasPellet(int x, int y)
        {
            if (!IsInside(x, y)) return false;
            return Tiles[x, y] == 2;
        }

        public bool HasPowerPellet(int x, int y)
        {
            if (!IsInside(x, y)) return false;
            return Tiles[x, y] == 3;
        }

        public void CollectPellet(int x, int y)
        {
            if (!IsInside(x, y)) return;
            if (Tiles[x, y] == 2 || Tiles[x, y] == 3)
                Tiles[x, y] = 1;
        }

        public bool AllPelletsCollected()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (Tiles[x, y] == 2 || Tiles[x, y] == 3)
                        return false;

            return true;
        }
    }
}
