using Raylib_cs;
using static Raylib_cs.Raylib;

namespace _2048
{
    public static class Game
    {
        public const int GridSize = 4;
        public const int TileSize = 100;
        public const int TileSpacing = 10;

        public const int UiTop = 90;
        public const int OuterPadding = 15;

        public static int ScreenWidth { get; private set; }
        public static int ScreenHeight { get; private set; }

        static Board board = null!;
        static int score;
        static bool gameOver;
        static bool won;

        public static void Init()
        {
            int boardPx = GridSize * TileSize + (GridSize - 1) * TileSpacing;
            ScreenWidth = boardPx +2*OuterPadding;
            ScreenHeight = UiTop + boardPx + OuterPadding;

            board = new Board(GridSize);
            score = 0;
            gameOver = false;
            won = false;

            board.Clear();
            board.SpawnRandomTile();
            board.SpawnRandomTile();
        }

        public static void Update()
        {
            if (IsKeyPressed(KeyboardKey.R))
            {
                Init();
                return;
            }

            if (!gameOver)
            {
               
                bool moved = false;
                int gained = 0;

                if (IsKeyPressed(KeyboardKey.Left) || IsKeyPressed(KeyboardKey.A))
                    moved = board.Move(Direction.Left, out gained);
                else if (IsKeyPressed(KeyboardKey.Right) || IsKeyPressed(KeyboardKey.D))
                    moved = board.Move(Direction.Right, out gained);
                else if (IsKeyPressed(KeyboardKey.Up) || IsKeyPressed(KeyboardKey.W))
                    moved = board.Move(Direction.Up, out gained);
                else if (IsKeyPressed(KeyboardKey.Down) || IsKeyPressed(KeyboardKey.S))
                    moved = board.Move(Direction.Down, out gained);

                if (moved)
                {
                    score += gained;
                    board.SpawnRandomTile();
                }
            }
            if (!board.HasAnyMove())
                gameOver = true;

            if (!won && board.HasTileAtLeast(2048))
                won = true;
        }


        public static void Draw()
        {
            
            board.Draw(GetBoardStartX(), GetBoardStartY());
            DrawUI();
        }

        static int GetBoardStartX()
        {
            int boardPx = GridSize * TileSize + (GridSize - 1) * TileSpacing;
            return (ScreenWidth - boardPx) / 2;
        }

        static int GetBoardStartY() => UiTop ;

        static void DrawUI()
        {
            DrawText("2048", OuterPadding, 15, 36, Colors.TitlePink);

            string scoreText = $"Score: {score}";
            int scoreSize = 22;
            int scoreWidth = MeasureText(scoreText, scoreSize);
            DrawText(scoreText, ScreenWidth - OuterPadding - scoreWidth, 25, scoreSize, Colors.TextPink);

            DrawText("Arrows / WASD to move, R to restart", OuterPadding, 55, 16, Colors.TextPink);

            if (won)
            {
                DrawRectangle(0, 0, ScreenWidth, ScreenHeight, new Color(0, 0, 0, 120));
                int panelWidth = 430;
                int panelHeight = 120;
                int panelX = (ScreenWidth - panelWidth) / 2;
                int panelY = UiTop + 140;

                DrawRectangleRounded(new Rectangle(panelX, panelY, panelWidth, panelHeight), 0.2f, 10, new Color(255, 230, 240, 230));

                DrawRectangleRoundedLines(new Rectangle(panelX, panelY, panelWidth, panelHeight), 0.2f, 10, Colors.GameOverPink);

                string t = "YOU WON!";
                int fs = 36;
                int tw = MeasureText(t, fs);
                DrawText(t, panelX + (panelWidth - tw) / 2, panelY + UiTop / 2, fs, Colors.WinPink);
            }

            if (gameOver)
            {
                DrawRectangle(0, 0, ScreenWidth, ScreenHeight, new Color(0,0,0,120));
                int panelWidth = 430;
                int panelHeight = 120;
                int panelX = (ScreenWidth - panelWidth) / 2;
                int panelY = UiTop + 140;

                DrawRectangleRounded(new Rectangle(panelX, panelY, panelWidth, panelHeight), 0.2f, 10, new Color(255, 230, 240, 230));

                DrawRectangleRoundedLines(new Rectangle(panelX, panelY, panelWidth, panelHeight), 0.2f, 10, Colors.GameOverPink);

                string t = "GAME OVER (press R)";
                int fs = 36;
                int tw = MeasureText(t, fs);
                DrawText(t, panelX + (panelWidth - tw) / 2, panelY+UiTop/2, fs, Colors.GameOverPink);
            }
        }
    }
}
