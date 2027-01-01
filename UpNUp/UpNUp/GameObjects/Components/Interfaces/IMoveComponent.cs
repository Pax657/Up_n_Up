using System.Numerics;

namespace UpNUp.GameObjects.Components.Interfaces;

public interface IMoveComponent
{
    public Vector2 Position { get; set; }
    public float Speed { get; }
    public Vector2 Size { get; }
    public float VelocityY { get; }
    void Bounce(float force);

    public void Move(float fixedDeltaTime); //fixedDeltaTime para las físicas
}
