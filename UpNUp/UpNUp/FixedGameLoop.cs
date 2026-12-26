using System.Numerics;
using Raylib_cs;
using UpNUp.GameObjects;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Levels;

namespace UpNUp;

public class FixedGameLoop
{
    private const int FPS = 60;
    private int screenWidth = 1080;
    private int screenHeight = 720;

    public int ScreenWidth => screenWidth; //para poder acceder al valor sin modificarlo

    //Lista para los gameobjects y no tener que llamar uno a uno
    private List<IGameObject> gameObjects = new List<IGameObject>();

    public Level Level { get; private set; }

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
        foreach(var obj in gameObjects)
        {
            obj.FixedUpdate(fixedDeltaTime);
        }
    }

    private void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Up N Up");
        Raylib.SetTargetFPS(FPS);

        Level = new Level();

        gameObjects.Add(new Player(new Vector2(100, 450), this));
        gameObjects.Add(new BasicEnemy(new Vector2(400, 450), this));
    }

    private void ReadInput(float deltaTime)
    {
        foreach (var obj in gameObjects)
        {
            obj.Input();
        }
    }

    private void Update(float deltaTime)
    {
        foreach (var obj in gameObjects)
        {
            obj.Update(deltaTime);
        }   
    }

    private void Render()
    {
        //render
        Raylib.BeginDrawing();

        //clear the screen
        Raylib.ClearBackground(Color.Black);

        Level.Render();

        //draw the gameobjects
        foreach (var obj in gameObjects)
        {
            obj.Render();
        }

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
