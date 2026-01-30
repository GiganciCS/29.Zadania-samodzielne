namespace zadanie3;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        const int WIDTH = 800;
        const int HEIGHT = 600;

        Raylib.InitWindow(WIDTH, HEIGHT, "Oczy sie paczo");
        Raylib.SetTargetFPS(60);

        int centerX = Raylib.GetScreenWidth() / 2;
        int centerY = Raylib.GetScreenHeight() / 2;
        int eyeRadius = 50;
        int pupilRadius = 20;

        while(!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Gray);
            DrawEyes(centerX-70, centerY, eyeRadius, pupilRadius);
            DrawEyes(centerX+70, centerY, eyeRadius, pupilRadius);

            Raylib.EndDrawing();
        }
        Raylib.CloseWindow();
    }

    public static void DrawEyes(int centerX, int centerY, int eyeRadius, int pupilRadius)
    {
        Raylib.DrawCircle(centerX, centerY, eyeRadius, Color.White);
        Raylib.DrawCircle(centerX, centerY, pupilRadius, Color.Black);
    }
}
