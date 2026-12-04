using Raylib_cs;
using System.Numerics;

namespace UpNUp.GameObjects;

public class Player
{
    private const int spriteSize = 64;
    public Vector2 Position { get; set; }
    public float Speed { get; set; } = 20;
    public float JumpForce { get; set; } = 10;

    public Player(Vector2 position)
    {
        Position = position;
    }

    public void ReadInput()
    {
        if (Raylib.IsKeyDown(KeyboardKey.A))
        {
            Position = new Vector2(Position.X - Speed, Position.Y);
        }
        if (Raylib.IsKeyDown(KeyboardKey.D))
        {
            Position = new Vector2(Position.X + Speed, Position.Y);
        }
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            Position = new Vector2(Position.X, Position.Y - JumpForce);
        }
    }

    private double time = Raylib.GetTime();

    public void Update(float deltaTime)
    {
        ReadInput();

        // Apply gravity
        Position = new Vector2(Position.X, Position.Y + (float)(9.81 * deltaTime));
        // Check for ground collision
        if (Position.Y > 500) // Assuming ground is at y=500
        {
            Position = new Vector2(Position.X, 500);
        }
    }

    public void Render()
    {
        Raylib.DrawRectangle((int)Position.X, (int)Position.Y, spriteSize, spriteSize, Color.Red);
    }
}
