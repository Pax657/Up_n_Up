using System.Numerics;

namespace UpNUp.GameObjects.Components.Interfaces;

public interface IMoveComponent
{
    public Vector2 Position { get; }
    public float Speed { get; }
    public float Size { get; }
    public float VelocityY { get; }
    void Bounce(float force);

    public void Move(float fixedDeltaTime); //fixedDeltaTime para las físicas
}
