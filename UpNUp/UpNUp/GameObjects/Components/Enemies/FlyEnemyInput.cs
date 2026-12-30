using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components.Enemies;

public class FlyEnemyInput : AGameObjectComponent, IInputComponent
{
    public float MoveDirection { get; set; }

    public bool JumpPressed { get; set; }

    private String[] currentDisplay { get; set; }
    public bool JumpKeyDown { get; set; }

    public float bounceForce { get; } = 600;

    public FlyEnemyInput(AGameObject owner, String[] _currentDisplay) : base(owner)
    {
        MoveDirection = -1f; // Inicia moviéndose hacia la derecha
        JumpPressed = false;
        currentDisplay = _currentDisplay;
    
    }
    public void Input()
    {
        int casillaX = (int) Owner.MoveComponent.Position.X / 30;
        int casillaY = (int) Owner.MoveComponent.Position.Y / 30;

        char[] lineNext = currentDisplay[casillaY].ToCharArray();
        
        Console.WriteLine(casillaX);
        if (MoveDirection > 0) // Si llega al borde derecho de una plataforma, cambia de dirección
        {
            if ( casillaX + 1 >= lineNext.Length || lineNext[casillaX + 1] == 'P' || casillaX > 33)
            {
                MoveDirection = -1f; // Mueve hacia la izquierda
            }
           
        }
        else if (MoveDirection <= 0) // Si llega al borde derecho de una plataforma, cambia de dirección
        {
            if (casillaX - 1 < 0 || lineNext[casillaX - 1] == 'P')
            {
                MoveDirection = 1f; // Mueve hacia la izquierda
            }
        }
    }
}
