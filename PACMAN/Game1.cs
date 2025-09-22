using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;

namespace PACMAN
{
    public class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        TileMap map;
        Player player;
        List<GhostBase> ghosts = new List<GhostBase>();

        Texture2D pixel;
        SpriteFont font;

        Texture2D texPacman;
        class GhostSprites { public Texture2D normal, fright, eaten; }
        Dictionary<GhostBase, GhostSprites> ghostSprites = new Dictionary<GhostBase, GhostSprites>();
        Texture2D texCoinSmall, texCoinPower;

        Point leftPortal, rightPortal;
        int portalRow;
        Texture2D portalGlowLeft, portalGlowRight;

        float pacmanMouth = 0f; int pacmanMouthDir = 1;
        float powerPulseTime = 0f;

        int lives = 3;
        bool debugDraw = false;
        bool isFullscreen = false;

        DifficultySettings easy = new DifficultySettings { GhostSpeed = 70f, PathRecalcInterval = 0.7f, Randomness = 0.35, PredictionDepth = 2, Coordination = false, FrightenedDuration = 9f };
        DifficultySettings medium = new DifficultySettings { GhostSpeed = 90f, PathRecalcInterval = 0.40f, Randomness = 0.2, PredictionDepth = 4, Coordination = true, FrightenedDuration = 7f };
        DifficultySettings hard = new DifficultySettings { GhostSpeed = 100f, PathRecalcInterval = 0.20f, Randomness = 0.05, PredictionDepth = 6, Coordination = true, FrightenedDuration = 5f };
        DifficultySettings currentDifficulty;

        string[] bigMap28x31 = new string[] {
            "0000000000000000000000000000",
            "0............00............0",
            "0.0000.00000.00.00000.0000.0",
            "0o0  0.     .  .     .0  0o0",
            "0.0  0.0000.0000.0000.0  0.0",
            "0.0  0................0  0.0",
            "0.0000.0000.00.00.0000.0000",
            "0......0   ..00..   0......0",
            "000000.0 0 0.00.0 0 0.000000",
            "000000.0 0 0....0 0 0.000000",
            "000000.0 0 000000 0 0.000000",
            "0..........00  00..........0",
            "0.0000.000.00  00.000.000..0",
            "0.0  0. 0.          .0  0.0",
            "0o0  0. 0. 00000000 .0  0o0",
            "0.0  0.   . 0      0 .   0.0",
            "0.0  00000. 0 0000 0 .0000.0",
            "0.0        .   00   .      0",
            "0.00000000.00 00 00.000000.",
            "0..........00      00......0",
            "0.0000.000.00000000.0000...0",
            "0.0  0. 0.          .0  0.0",
            "0o0  0. 0. 00000000 .0  0o0",
            "0.0  0.   . 0      0 .   0.0",
            "0.0  00000. 0 0000 0 .0000.0",
            "0.0        .   00   .      0",
            "0.00000000.00 00 00.0000000",
            "0............00............0",
            "0000000000000000000000000000"
        };

        Point playerStart = new Point(1, 1);
        Point ambusherStart = new Point(13, 13);
        Point interceptorStart = new Point(14, 13);
        Point heatmapStart = new Point(13, 15);
        Point flankerStart = new Point(14, 15);

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            graphics.PreferredBackBufferWidth = 1280;
            graphics.PreferredBackBufferHeight = 900;
            graphics.SynchronizeWithVerticalRetrace = true;
        }

        protected override void Initialize() { base.Initialize(); }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });

            try { font = Content.Load<SpriteFont>("DefaultFont"); } catch { font = null; }

            int tile = 28;
            map = new TileMap(bigMap28x31, tileSize: tile);

            graphics.PreferredBackBufferWidth = map.Width * map.TileSize;
            graphics.PreferredBackBufferHeight = map.Height * map.TileSize + 80;
            graphics.ApplyChanges();

            SetupPortals();

            player = new Player(playerStart, map) { Speed = 110f };
            currentDifficulty = medium;

            ghosts.Clear();
            var ambusher = new AmbusherGhost(ambusherStart, map, predictionDepth: currentDifficulty.PredictionDepth) { DrawColor = Color.Orange };
            var interceptor = new InterceptorGhost(interceptorStart, map, simDepth: currentDifficulty.PredictionDepth) { DrawColor = Color.CornflowerBlue };
            var heatmap = new HeatmapGhost(heatmapStart, map) { DrawColor = Color.MediumVioletRed };
            var flanker = new FlankerGhost(flankerStart, map, predictionDepth: currentDifficulty.PredictionDepth, sideBias: 1) { DrawColor = Color.LimeGreen };
            ghosts.Add(ambusher); ghosts.Add(interceptor); ghosts.Add(heatmap); ghosts.Add(flanker);
            ApplyDifficultyToGhosts();

            texPacman = MakePacman(map.TileSize, Color.Yellow, 0.3f, player.CurrentDir);

            ghostSprites.Clear();
            foreach (var g in ghosts) ghostSprites[g] = BuildGhostSprites(g.DrawColor);

            texCoinSmall = MakeCoin(map.TileSize / 2, new Color(255, 220, 60), new Color(240, 160, 30), Color.White * 0.8f);
            texCoinPower = MakeCoin((int)(map.TileSize * 0.8f), new Color(255, 140, 70), new Color(200, 45, 20), Color.White * 0.7f);

            portalGlowLeft = MakePortalGlow(map.TileSize, map.TileSize * 3, Color.DeepSkyBlue, Color.MediumPurple);
            portalGlowRight = MakePortalGlow(map.TileSize, map.TileSize * 3, Color.MediumPurple, Color.DeepSkyBlue);
        }

        void ApplyDifficultyToGhosts()
        {
            foreach (var g in ghosts)
            {
                g.Speed = currentDifficulty.GhostSpeed;
                g.RecalcInterval = currentDifficulty.PathRecalcInterval;
            }
        }

        protected override void Update(GameTime gameTime)
        {
            var kb = Keyboard.GetState();
            if (kb.IsKeyDown(Keys.Escape)) Exit();

            if ((kb.IsKeyDown(Keys.F11) && !prevKb.IsKeyDown(Keys.F11)) ||
                (kb.IsKeyDown(Keys.Enter) && kb.IsKeyDown(Keys.LeftAlt) && !prevKb.IsKeyDown(Keys.Enter)))
            {
                isFullscreen = !isFullscreen;
                graphics.HardwareModeSwitch = false;        
                graphics.IsFullScreen = isFullscreen;
                graphics.ApplyChanges();
            }

            if (kb.IsKeyDown(Keys.D1) && !prevKb.IsKeyDown(Keys.D1)) { currentDifficulty = easy; ApplyDifficultyToGhosts(); }
            if (kb.IsKeyDown(Keys.D2) && !prevKb.IsKeyDown(Keys.D2)) { currentDifficulty = medium; ApplyDifficultyToGhosts(); }
            if (kb.IsKeyDown(Keys.D3) && !prevKb.IsKeyDown(Keys.D3)) { currentDifficulty = hard; ApplyDifficultyToGhosts(); }

            if (kb.IsKeyDown(Keys.F3) && !prevKb.IsKeyDown(Keys.F3)) debugDraw = !debugDraw;

            player.Update(gameTime, kb);

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            pacmanMouth += pacmanMouthDir * dt * 2.5f;
            if (pacmanMouth > 1f) { pacmanMouth = 1f; pacmanMouthDir = -1; }
            if (pacmanMouth < 0f) { pacmanMouth = 0f; pacmanMouthDir = 1; }
            texPacman = MakePacman(map.TileSize, Color.Yellow, pacmanMouth, player.CurrentDir);

            powerPulseTime += dt;

            if (map.HasPellet(player.Tile.X, player.Tile.Y)) map.CollectPellet(player.Tile.X, player.Tile.Y);
            else if (map.HasPowerPellet(player.Tile.X, player.Tile.Y))
            {
                map.CollectPellet(player.Tile.X, player.Tile.Y);
                foreach (var g in ghosts) g.SetFrightened(currentDifficulty.FrightenedDuration);
            }

            foreach (var g in ghosts) g.Update(gameTime, player, ghosts);

            WrapThroughPortals(ref player.Tile, ref player.Position);
            foreach (var g in ghosts)
            {
                var tile = g.Tile;
                var pos = g.Position;
                WrapThroughPortals(ref tile, ref pos);
                g.Tile = tile; g.Position = pos;
            }

            foreach (var g in ghosts)
            {
                float dist = Vector2.Distance(player.Position, g.Position);
                if (dist < map.TileSize * 0.6f)
                {
                    if (g.State == GhostState.Frightened) g.SetEaten();
                    else if (g.State != GhostState.Eaten)
                    {
                        lives--;
                        if (lives <= 0) { lives = 3; ReloadLevel(); }
                        else { ResetPositions(); }
                        break;
                    }
                }
            }

            if (map.AllPelletsCollected())
            {
                map = new TileMap(bigMap28x31, tileSize: map.TileSize);
                SetupPortals();
                ResetPositions();
                texCoinSmall = MakeCoin(map.TileSize / 2, new Color(255, 220, 60), new Color(240, 160, 30), Color.White * 0.8f);
                texCoinPower = MakeCoin((int)(map.TileSize * 0.8f), new Color(255, 140, 70), new Color(200, 45, 20), Color.White * 0.7f);
            }

            prevKb = kb;
            base.Update(gameTime);
        }

        KeyboardState prevKb;

        void ResetPositions()
        {
            player = new Player(playerStart, map) { Speed = player.Speed };
            foreach (var g in ghosts)
            {
                g.ResetToSpawn();
                g.Speed = currentDifficulty.GhostSpeed;
                g.RecalcInterval = currentDifficulty.PathRecalcInterval;
            }
        }

        void ReloadLevel()
        {
            map = new TileMap(bigMap28x31, tileSize: map.TileSize);
            SetupPortals();
            ResetPositions();
        }

        void SetupPortals()
        {
            portalRow = map.Height / 2;

            int searchSpan = 6;
            int chosen = portalRow;
            for (int offs = 0; offs <= searchSpan; offs++)
            {
                int up = Math.Max(1, portalRow - offs);
                int dn = Math.Min(map.Height - 2, portalRow + offs);
                if (!map.IsWall(1, up) && !map.IsWall(map.Width - 2, up)) { chosen = up; break; }
                if (!map.IsWall(1, dn) && !map.IsWall(map.Width - 2, dn)) { chosen = dn; break; }
            }
            portalRow = chosen;

            leftPortal = new Point(0, portalRow);
            rightPortal = new Point(map.Width - 1, portalRow);

            map.Tiles[leftPortal.X, leftPortal.Y] = 1; 
            map.Tiles[rightPortal.X, rightPortal.Y] = 1; 

            map.Tiles[1, portalRow] = Math.Max(map.Tiles[1, portalRow], 1);
            map.Tiles[map.Width - 2, portalRow] = Math.Max(map.Tiles[map.Width - 2, portalRow], 1);
        }

        void WrapThroughPortals(ref Point tile, ref Vector2 pos)
        {

            if (tile.X == leftPortal.X && tile.Y == portalRow)
            {
                tile = new Point(rightPortal.X - 1, rightPortal.Y);
                pos = new Vector2(tile.X * map.TileSize, tile.Y * map.TileSize);
            }
            else if (tile.X == rightPortal.X && tile.Y == portalRow)
            {
                tile = new Point(leftPortal.X + 1, leftPortal.Y);
                pos = new Vector2(tile.X * map.TileSize, tile.Y * map.TileSize);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(5, 5, 10));
            spriteBatch.Begin();

            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    Rectangle r = new Rectangle(x * map.TileSize, y * map.TileSize, map.TileSize, map.TileSize);
                    int t = map.Tiles[x, y];

                    if (t == 0)
                    {
                        spriteBatch.Draw(pixel, r, Color.DarkBlue * 0.95f);
                        var inset = new Rectangle(r.X + 3, r.Y + 3, r.Width - 6, r.Height - 6);
                        spriteBatch.Draw(pixel, inset, new Color(0, 0, 40) * 0.2f);
                    }
                    else
                    {
                        spriteBatch.Draw(pixel, r, new Color(8, 8, 8));

                        if (t == 2)
                        {
                            var p = new Vector2(r.Center.X - texCoinSmall.Width / 2, r.Center.Y - texCoinSmall.Height / 2);
                            spriteBatch.Draw(texCoinSmall, p, Color.White);
                        }
                        else if (t == 3)
                        {
                            float pulse = 1f + 0.07f * (float)Math.Sin(powerPulseTime * 3.0f);
                            int w = (int)(texCoinPower.Width * pulse);
                            int h = (int)(texCoinPower.Height * pulse);
                            var dst = new Rectangle(r.Center.X - w / 2, r.Center.Y - h / 2, w, h);
                            spriteBatch.Draw(texCoinPower, dst, Color.White);
                        }
                    }
                }
            }

            DrawPortals();

            spriteBatch.Draw(texPacman, player.Position, Color.White);

            foreach (var g in ghosts)
            {
                var set = ghostSprites[g];
                Texture2D use = g.State == GhostState.Frightened ? set.fright :
                                g.State == GhostState.Eaten ? set.eaten :
                                                                 set.normal;
                spriteBatch.Draw(use, g.Position, Color.White);
            }

            if (font != null)
            {
                string hud = $"Lives: {lives}   Diff: {(currentDifficulty == easy ? "Easy" : currentDifficulty == medium ? "Medium" : "Hard")}   Debug(F3): {(debugDraw ? "On" : "Off")}   Fullscreen(F11/Alt+Enter): {(isFullscreen ? "On" : "Off")}";
                spriteBatch.DrawString(font, hud, new Vector2(6, map.Height * map.TileSize + 10), Color.White);
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }

        void DrawPortals()
        {
            var ypx = portalRow * map.TileSize + map.TileSize / 2 - portalGlowLeft.Height / 2;
            spriteBatch.Draw(portalGlowLeft, new Vector2(-portalGlowLeft.Width + 6, ypx), Color.White * 0.9f);
            // Правий
            spriteBatch.Draw(portalGlowRight, new Vector2(map.Width * map.TileSize - 6, ypx), Color.White * 0.9f);
        }

        GhostSprites BuildGhostSprites(Color body)
        {
            int t = map.TileSize;
            return new GhostSprites
            {
                normal = MakeGhost(t, (int)(t * 1.05f), body, Color.White, Color.Blue),
                fright = MakeGhost(t, (int)(t * 1.05f), Color.CornflowerBlue, Color.White, Color.Blue),
                eaten = MakeGhost(t, (int)(t * 1.05f), Color.LightGray, Color.White, Color.Blue)
            };
        }

        Texture2D MakePacman(int size, Color color, float mouthOpen01, Direction look)
        {
            var tex = new Texture2D(GraphicsDevice, size, size);
            var data = new Color[size * size];

            int r = size / 2;
            Vector2 center = new Vector2(r, r);

            float baseAngle =
                  look == Direction.Right ? 0f
                : look == Direction.Down ? MathHelper.PiOver2
                : look == Direction.Left ? MathHelper.Pi
                : look == Direction.Up ? -MathHelper.PiOver2
                : 0f;

            float mouth = MathHelper.Lerp(MathHelper.ToRadians(20f), MathHelper.ToRadians(70f),
                                          MathHelper.Clamp(mouthOpen01, 0f, 1f));

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2(x, y);
                    float dist = Vector2.Distance(p, center);
                    if (dist > r) { data[y * size + x] = Color.Transparent; continue; }

                    float ang = (float)Math.Atan2(p.Y - center.Y, p.X - center.X);
                    float delta = MathHelper.WrapAngle(ang - baseAngle);
                    bool inMouth = Math.Abs(delta) < mouth * 0.5f;

                    float edge = MathHelper.Clamp((r - dist) / r, 0f, 1f);
                    var body = Color.Lerp(color, new Color(255, 255, 200), 1f - (edge * 0.7f));

                    data[y * size + x] = inMouth ? Color.Transparent : body;
                }
            }

            int eyeR = Math.Max(1, size / 14);
            int eyeX = r + (look == Direction.Left ? -r / 4 : r / 4);
            int eyeY = r - r / 3;
            PlotCircle(data, size, eyeX, eyeY, eyeR, Color.Black);

            tex.SetData(data);
            return tex;
        }

        Texture2D MakeGhost(int w, int h, Color body, Color eyeWhite, Color pupil)
        {
            var tex = new Texture2D(GraphicsDevice, w, h);
            var data = new Color[w * h];
            Array.Fill(data, Color.Transparent);

            int headR = w / 2;
            int headH = headR;
            Vector2 headC = new Vector2(headR, headR);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool paint = false;

                    if (y <= headH) { var p = new Vector2(x, y); if (Vector2.Distance(p, headC) <= headR) paint = true; }
                    else { if (x >= 0 && x < w) paint = true; }

                    int scallopR = Math.Max(2, w / 10);
                    int cy = h - scallopR / 2;
                    for (int i = 0; i < 3; i++)
                    {
                        int cx = (w / 4) * (i + 1);
                        var p = new Vector2(x, y);
                        if (Vector2.Distance(p, new Vector2(cx, cy)) < scallopR)
                        {
                            if (y > h - scallopR) paint = false;
                        }
                    }

                    if (paint)
                    {
                        float gy = y / (float)h;
                        var shade = Color.Lerp(body, new Color(255, 255, 255), 0.08f - gy * 0.08f);
                        data[y * w + x] = shade;
                    }
                }
            }

            int eyeR = Math.Max(2, w / 8);
            int pupilR = Math.Max(1, eyeR / 2);
            int eyeY = headR;
            int eyeX1 = w / 2 - eyeR - 2;
            int eyeX2 = w / 2 + eyeR + 2;

            FillCircle(data, w, h, eyeX1, eyeY, eyeR, eyeWhite);
            FillCircle(data, w, h, eyeX2, eyeY, eyeR, eyeWhite);
            FillCircle(data, w, h, eyeX1 + 1, eyeY + 1, pupilR, pupil);
            FillCircle(data, w, h, eyeX2 + 1, eyeY + 1, pupilR, pupil);

            tex.SetData(data);
            return tex;
        }

        Texture2D MakeCoin(int diameter, Color center, Color rim, Color shine)
        {
            var tex = new Texture2D(GraphicsDevice, diameter, diameter);
            var data = new Color[diameter * diameter];

            int r = diameter / 2;
            Vector2 c = new Vector2(r, r);

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    var p = new Vector2(x, y);
                    float dist = Vector2.Distance(p, c);
                    if (dist > r) { data[y * diameter + x] = Color.Transparent; continue; }

                    float t = MathHelper.Clamp(1f - dist / r, 0f, 1f);
                    var baseCol = Color.Lerp(rim, center, t);

                    float dx = (x - (c.X - r * 0.35f)) / (r * 0.6f);
                    float dy = (y - (c.Y - r * 0.45f)) / (r * 0.4f);
                    float highlight = 1f - MathHelper.Clamp(dx * dx + dy * dy, 0f, 1f);
                    var final = Color.Lerp(baseCol, shine, highlight * 0.3f);

                    if (dist >= r - 1.2f) final = Color.Lerp(final, rim, 0.8f);

                    data[y * diameter + x] = final;
                }
            }

            tex.SetData(data);
            return tex;
        }

        Texture2D MakePortalGlow(int w, int h, Color inner, Color outer)
        {
            var tex = new Texture2D(GraphicsDevice, w, h);
            var data = new Color[w * h];
            Vector2 c = new Vector2(w, h / 2f); 
            float rx = w * 1.4f;                
            float ry = h * 0.48f;               

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - c.X) / rx;
                    float dy = (y - c.Y) / ry;
                    float d = dx * dx + dy * dy; 
                    if (d > 1f) { data[y * w + x] = Color.Transparent; continue; }

                    float t = 1f - d;
                    var col = Color.Lerp(outer, inner, MathHelper.Clamp(t * 1.5f, 0f, 1f));
                    col *= MathHelper.Clamp(t * 1.2f, 0f, 1f); 
                    data[y * w + x] = col;
                }
            }
            tex.SetData(data);
            return tex;
        }

        void FillCircle(Color[] data, int w, int h, int cx, int cy, int r, Color col)
        {
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (x * x + y * y <= r * r)
                    {
                        int px = cx + x, py = cy + y;
                        if (px >= 0 && px < w && py >= 0 && py < h) data[py * w + px] = col;
                    }
        }
        void PlotCircle(Color[] data, int size, int cx, int cy, int r, Color col)
        {
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (x * x + y * y <= r * r)
                    {
                        int px = cx + x, py = cy + y;
                        if (px >= 0 && px < size && py >= 0 && py < size) data[py * size + px] = col;
                    }
        }
    }
}
