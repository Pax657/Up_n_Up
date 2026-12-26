using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace UpNUp.GameObjects.Components;

public interface IMoveComponent
{
    public Vector2 Position { get; }
    public float Speed { get; }
    public float Size { get; }
    public float VelocityY { get; }
    void Bounce(float force);

    public void Move(float fixedDeltaTime); //fixedDeltaTime para las físicas
}
