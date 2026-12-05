using Raylib_cs;
using System.Numerics;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects.Characters;

public class Player : CharacterGameObject
{
    public float Speed { get; set; } = 300;
    public float JumpForce { get; set; } = 600;
    private float gravity = 1500;

    public Player(Vector2 position, FixedGameLoop parent) : base(parent)
    {
        InputComponent = new PlayerInput(this); //lee el input del jugador
        MoveComponent = new PlayerMovement(position, Speed, JumpForce, gravity, this); //lee el input y aplica el movimiento al jugador
        RenderComponent = new PlayerRender(this); //renderiza al jugador en la pantalla
    }

    /*public void ReadInput(float deltaTime)
    {
        if (Raylib.IsKeyDown(KeyboardKey.A))
        {
            Position = new Vector2(Position.X - Speed * deltaTime, Position.Y);
        }
        if (Raylib.IsKeyDown(KeyboardKey.D))
        {
            Position = new Vector2(Position.X + Speed * deltaTime, Position.Y);
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Space) && Position.Y >= 650)
        {
            velocityY = -JumpForce; // Apply jump force
        }
    }
    
    private double time = Raylib.GetTime();

    public void Update(float deltaTime)
    {

        // Apply gravity
        velocityY += gravity * deltaTime;
        Position = new Vector2(Position.X, Position.Y + velocityY);
        // Check for ground collision
        if (Position.Y > 650) // Assuming ground is at y=650
        {
            Position = new Vector2(Position.X, 650);
            velocityY = 0; // Stop falling
        }
    }

    public void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, spriteSize, spriteSize, Color.Red);
    }
    */
}
