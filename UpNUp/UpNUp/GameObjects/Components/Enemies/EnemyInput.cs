using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components.Enemies;

public class EnemyInput : AGameObjectComponent, IInputComponent
{
    public float MoveDirection { get; set; }
    public bool JumpPressed { get; set; }

    private String[] currentDisplay { get; set; }
    public bool JumpKeyDown { get; set; }
    public float bounceForce { get; } = 400;

    public EnemyInput(AGameObject owner, String[] _currentDisplay) : base(owner)
    {
        MoveDirection = 1f; // Inicia moviéndose hacia la derecha
        JumpPressed = false;
        currentDisplay = _currentDisplay;
    }
    public void Input()
    {
        float x = Owner.MoveComponent.Position.X;

        int casillaX = (int) Owner.MoveComponent.Position.X / 30;
        int casillaY = (int) Owner.MoveComponent.Position.Y / 30;

        char[] lineBelow = currentDisplay[casillaY + 1].ToCharArray();

        if (casillaX > 33) // Si llega al borde derecho, cambia de dirección
        {
            MoveDirection = -1f; // Mueve hacia la izquierda       
        }
        else if(lineBelow[casillaX + 1] != 'P') // Si llega al borde derecho de una plataforma, cambia de dirección
        {
            MoveDirection = -1f; // Mueve hacia la izquierda
        }
        else if (casillaX <= 0) // Si llega al borde izquierdo, cambia de dirección
        {
            MoveDirection = 1f; // Mueve hacia la derecha
        }else if(lineBelow[casillaX] != 'P')// Si llega al borde izquierdo de una plataforma, cambia de dirección
        {
            MoveDirection = 1f; // Mueve hacia la derecha
        }
    }

}
