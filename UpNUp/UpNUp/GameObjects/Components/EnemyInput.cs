using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components;

public class EnemyInput : AGameObjectComponent, IInputComponent
{
    public float MoveDirection { get; set; }
    public bool JumpPressed { get; set; }
    public EnemyInput(AGameObject owner) : base(owner)
    {
        MoveDirection = 1f; // Inicia moviéndose hacia la derecha
        JumpPressed = false;
    }
    public void Input()
    {
        float x = Owner.MoveComponent.Position.X;
        if(x >= 1048) // Si llega al borde derecho, cambia de dirección
        {
            MoveDirection = -1f; // Mueve hacia la izquierda
        }
        else if (x <= 0) // Si llega al borde izquierdo, cambia de dirección
        {
            MoveDirection = 1f; // Mueve hacia la derecha
        }
    }

}
