namespace zadanie4;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
       int screenWidth = 800; 
       int screenHeight = 600;

       Raylib.InitWindow(screenWidth, screenHeight, "Odbijający się kwadrat"); 
       Raylib.SetTargetFPS(60);

       int squareSize = 50; 
       int x = screenWidth / 2-squareSize / 2; 
       int y = screenHeight / 2-squareSize / 2; 
       int speedX = 5; 
       int speedY = 3;
       Random colorGen = new Random();
       int R = colorGen.Next(256);
       int G = colorGen.Next(256);
       int B = colorGen.Next(256);
       while(!Raylib.WindowShouldClose())
        {
            x += speedX;
            y += speedY;

            if(x <= 0 || x + squareSize >= screenWidth) 
            {
                speedX *= -1;
                R = colorGen.Next(256);
                G = colorGen.Next(256);
                B = colorGen.Next(256);
            }
            if(y <= 0 || y + squareSize >= screenHeight) 
            {
                speedY *= -1;
                R = colorGen.Next(256);
                G = colorGen.Next(256);
                B = colorGen.Next(256);
            }
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            

            Color newColor = new Color(R,G,B,255);

            Raylib.DrawRectangle(x, y, squareSize, squareSize, newColor);
            Raylib.EndDrawing();
        }
        Raylib.CloseWindow();
    }
}
