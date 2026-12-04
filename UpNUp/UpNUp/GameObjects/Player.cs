using Raylib_cs;
using System.Numerics;

namespace UpNUp.GameObjects;

public class Player
{
    private const int spriteSize = 32;
    public Vector2 Position { get; set; }
    public float Speed { get; set; } = 150;
    public float JumpForce { get; set; } = 100;
    private float gravity = 200;

    public Player(Vector2 position)
    {
        Position = position;
    }

    public void ReadInput(float deltaTime)
    {
        if (Raylib.IsKeyDown(KeyboardKey.A))
        {
            Position = new Vector2(Position.X - Speed * deltaTime, Position.Y);
        }
        if (Raylib.IsKeyDown(KeyboardKey.D))
        {
            Position = new Vector2(Position.X + Speed * deltaTime, Position.Y);
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            Position = new Vector2(Position.X, Position.Y - JumpForce);
        }
    }

    private double time = Raylib.GetTime();

    public void Update(float deltaTime)
    {
        ReadInput(deltaTime);

        // Apply gravity
        Position = new Vector2(Position.X, Position.Y + (float)(gravity * deltaTime));
        // Check for ground collision
        if (Position.Y > 650) // Assuming ground is at y=650
        {
            Position = new Vector2(Position.X, 650);
        }
    }

    public void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, spriteSize, spriteSize, Color.Red);
    }
}
