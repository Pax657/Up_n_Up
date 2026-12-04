using System.Numerics;
using Raylib_cs;
using UpNUp.GameObjects;

namespace UpNUp;

public class GameLoop
{
    private const int FPS = 60;
    private int screenWidth = 1920;
    private int screenHeight = 1080;
    private Player player;

    public void Run()
    {
        Init();
        double lastTime = Raylib.GetTime();

        while (!Raylib.WindowShouldClose())
        {
            double currentTime = Raylib.GetTime();
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;

            ReadInput();
            Update(deltaTime);
            Render();
        }
        Raylib.CloseWindow();
    }

    private void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Up N Up");
        Raylib.SetTargetFPS(FPS);
        player = new Player(new Vector2(100, 1000));
    }

    private void ReadInput()
    {
        player.ReadInput();
    }

    private void Update(float deltaTime)
    {
        player.Update(deltaTime);
    }

    private void Render()
    {
        //render
        Raylib.BeginDrawing();

        //clear the screen
        Raylib.ClearBackground(Color.Black);

        //draw the player
        player.Render();

        //render fps counter
        RenderFpsCounter();
    }

    private void RenderFpsCounter()
    {
        const int fpsFontSize = 20;
        const int fpsMargin = 10;

        int fps = Raylib.GetFPS();
        int textWidth = Raylib.MeasureText($"FPS: {fps}", fpsFontSize);

        int x = screenWidth - textWidth - fpsMargin;
        int y = screenHeight + 12;
        Raylib.DrawText($"FPS: {fps}", x, y, fpsFontSize, Color.Green);

    }
}
