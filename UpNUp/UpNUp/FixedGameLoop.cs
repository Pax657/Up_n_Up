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

    private string[] currentLevel;

    Sound bgMusic;

    public int ScreenWidth => screenWidth; //para poder acceder al valor sin modificarlo

    //Lista para los gameobjects y no tener que llamar uno a uno
    private List<IGameObject> gameObjects = new List<IGameObject>();

    public LevelGenerator levelGenerator { get; private set; }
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
        CheckPlayerNextLevel();

        levelGenerator.Update();

        gameObjects.RemoveAll(o => !o.IsActive); //eliminamos todos los que no estén activos
    }

    private void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Up N Up");
        Raylib.SetTargetFPS(FPS);
        
        //JUGADOR
        Player = new Player(new Vector2(100, screenHeight-30), this);
        gameObjects.Add(Player);

        //NIVEL
        levelGenerator = new LevelGenerator(this, Player);

        //ENEMIGOS
        gameObjects.AddRange(levelGenerator.getEnemies());
        
        //NIVEL ACTUAL
        currentLevel = levelGenerator.getCurrentDisplay();

        Raylib.InitAudioDevice();
        bgMusic = Raylib.LoadSound("Assets/music.mp3");

        Raylib.PlaySound(bgMusic);
    }

    private void AddGameObject(IGameObject obj)
    {
        gameObjects.Add(obj);
        obj.Initialize();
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

        levelGenerator.Render();

        //draw the gameobjects
        foreach (var obj in gameObjects)
        {
            obj.Render();
        }

        //render fps counter
        RenderFpsCounter();

        RenderLifeCounter();

        Raylib.EndDrawing();
    }

    //EVENTO
    private void CheckPlayerEnemyCollision()
    {
        foreach(var enemy in gameObjects.OfType<Enemy>())
        {
            if (!Player.IsActive) return; //si jugador muerto, salir
            if (!enemy.IsActive) continue; //si el enemigo NO está muerto, continuamos

            if (Player.DamageComponent.TryDealDamage(enemy) == true) continue; //se comprueba si el jugador pisa al enemigo
            //si continuamos...
            enemy.DamageComponent.TryDealDamage(Player); //el jugador sufre daño de contacto
        }
    }

    //EVENTO
    private void CheckPlayerNextLevel()
    {
        if (!Player.IsActive) return; //si jugador muerto, salir

        //Qué margen dejamos para que se detecte que el jugador ha salido de la pantalla
        int offset = 0;

        //Con qué altitud empieza el jugador en el nuevo nivel
        int extraJump = 60;

        if (Player.MoveComponent.Position.Y <= offset)
        {
            levelGenerator.generateNewRandomLevel(0);
            currentLevel = levelGenerator.getCurrentDisplay();
            ClearOldEnemiesAddNewEnemies();
            Player.MoveComponent.Position = new Vector2(Player.MoveComponent.Position.X, screenHeight - extraJump);
        }


    }

    //Elimina los anteriores enemigos y añade los nuevos
    private void ClearOldEnemiesAddNewEnemies()
    {
        gameObjects.RemoveAll(item => item is Enemy);
        gameObjects.AddRange(levelGenerator.getEnemies());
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

    private void RenderLifeCounter()
    {
        const int lifeFontSize = 20;
        const int lifeMargin = 10;

        int fps = Raylib.GetFPS();
        int textWidth = Raylib.MeasureText($"LIFE: {Player.LifeComponent.CurrentLife}", lifeFontSize);

        int x = lifeMargin;
        int y = lifeMargin;
        Raylib.DrawText($"LIFE: {Player.LifeComponent.CurrentLife}", x, y, lifeFontSize, Color.Green);

    }
}
