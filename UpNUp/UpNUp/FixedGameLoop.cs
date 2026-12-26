using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Raylib_cs;
using UpNUp.GameObjects;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Characters.Enemies;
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
    public Player Player { get; private set; }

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

        CheckPlayerEnemyCollision();
        gameObjects.RemoveAll(o => !o.IsActive); //eliminamos todos los que no estén activos
    }

    private void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Up N Up");
        Raylib.SetTargetFPS(FPS);

        //NIVEL
        Level = new Level();
        
        //JUGADOR
        Player = new Player(new Vector2(100, 450), this);
        gameObjects.Add(Player);

        //ENEMIGOS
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

    private void CheckPlayerEnemyCollision()
    {
        foreach(var enemy in gameObjects.OfType<Enemy>())
        {
            if (!enemy.IsActive) continue;
            if (!Raylib.CheckCollisionRecs(Player.Bounds, enemy.Bounds)) continue; //comprobamos SI NO SE TOCAN

            bool falling = Player.MoveComponent.VelocityY > 0;
            float playerFeet = Player.Bounds.Y + Player.Bounds.Height;
            bool stomp = playerFeet <= enemy.Bounds.Y + enemy.Bounds.Height / 2; //comprobamos sólo la mitad superior. Evita caer y matar de lado

            if(falling && stomp)
            {
                enemy.IsActive = false; //muere el enemigo
                Player.MoveComponent.Bounce(400); //el jugador rebota un poco
            }
            else
            {
                Player.IsActive = false; //CAMBIAR POR FUNCION RECIBIR DAÑO
            }
        }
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
