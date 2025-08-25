using Raylib_cs;
using System;

namespace Raylib_Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Initialization
            //--------------------------------------------------------------------------------------
            const int screenWidth = 800;
            const int screenHeight = 450;

            Raylib.InitWindow(screenWidth, screenHeight, "Raylib [C#] example - basic window");

            Raylib.SetTargetFPS(60);               // Set our game to run at 60 frames-per-second
            //--------------------------------------------------------------------------------------
            // Position variables
            string texto = "Hello World!";
            int larguraTela = 800; // ou GetScreenWidth()
            int tamanhoFonte = 20;
            int larguraTexto = Raylib_cs.Raylib.MeasureText(texto, tamanhoFonte);
            int posX = (larguraTela - larguraTexto) / 2, CirclePosX = Raylib.GetScreenWidth() / 2;
            int posY = screenHeight / 2, CirclePosY = posY - 10;
            // Main game loop
            while (!Raylib.WindowShouldClose())    // Detect window close button or ESC key
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.RayWhite);
                
                Raylib.DrawText(texto, posX, posY, 20, Color.Black);
                Raylib.DrawText("Use as setas para mover o texto!", 10, 10, 20, Color.DarkGray);
                Raylib.DrawCircle(CirclePosX, posY + 10, 5, Color.Black); // Desenha um ponto no centro do texto
                // Update
                // Move text with arrow keys
                if (Raylib.IsKeyDown(KeyboardKey.Right))
                {
                    posX += 5;
                }
                if (Raylib.IsKeyDown(KeyboardKey.Left))
                {
                    posX -= 5;
                }
                //----------------------------------------------------------------------------------
                Raylib.EndDrawing();

            }
        }

        private static int GetScreenWidth()
        {
            throw new NotImplementedException();
        }
    }
}