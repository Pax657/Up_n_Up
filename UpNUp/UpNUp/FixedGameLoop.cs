using System.Numerics;
using Raylib_cs;
using UpNUp.GameObjects.Characters;

namespace UpNUp;

public class FixedGameLoop
{
    private const int FPS = 60;
    private int screenWidth = 1080;
    private int screenHeight = 720;
    private Player player;

    public void Run()
    {
        Init();

        double fixedTimeStep = 1.0 / FPS;
        double lastTime = Raylib.GetTime();
        double lag = 0;

        while (!Raylib.WindowShouldClose())
        {
            double currentTime = Raylib.GetTime();
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;
            lag += deltaTime;

            ReadInput(deltaTime);
            Update(deltaTime);

            while(lag >= fixedTimeStep)
            {
                FixedUpdate((float)fixedTimeStep);
                lag -= fixedTimeStep;
            }

            Render();
        }
        Raylib.CloseWindow();
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        player.FixedUpdate(fixedDeltaTime);
    }

    private void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Up N Up");
        Raylib.SetTargetFPS(FPS);

        player = new Player(new Vector2(100, 650), this);
    }

    private void ReadInput(float deltaTime)
    {
        player.Input();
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

        Raylib.EndDrawing();
    }

    private void RenderFpsCounter()
    {
        const int fpsFontSize = 20;
        const int fpsMargin = 10;

        int fps = Raylib.GetFPS();
        int textWidth = Raylib.MeasureText($"FPS: {fps}", fpsFontSize);

        int x = screenWidth - textWidth - fpsMargin;
        int y = fpsMargin;
        Raylib.DrawText($"FPS: {fps}", x, y, fpsFontSize, Color.Green);

    }
}
