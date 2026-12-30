using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components.Interfaces;

public interface IInputComponent
{
    float MoveDirection { get; set; } //esto se va a leer en el MoveComponent
    bool JumpPressed { get; set; } //esto se va a leer en el MoveComponent
    bool JumpKeyDown{ get; set; }
    public float bounceForce { get; }
    void Input();
}
