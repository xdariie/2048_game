using Raylib_cs;
using static Raylib_cs.Raylib;

namespace _2048
{
    class Program
    {
        static void Main()
        {
            Game.Init();

            InitWindow(Game.ScreenWidth, Game.ScreenHeight, "2048");
            SetTargetFPS(60);

            while (!WindowShouldClose())
            {
                Game.Update();

                BeginDrawing();
                ClearBackground(Colors.BackgroundPink);
                Game.Draw();
                EndDrawing();
            }

            CloseWindow();
        }
    }
}
