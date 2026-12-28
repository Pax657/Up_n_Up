using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components;
//Vamos a leer del teclado y venir con la información de movimiento y salto para el PlayerMovement
public class PlayerInput : AGameObjectComponent, IInputComponent
{
    public PlayerInput(AGameObject owner) : base(owner)
    {

    }

    public float MoveDirection { get; set; } //esto se va a leer en el PlayerMovement
    public bool JumpPressed { get; set; } //esto se va a leer en el PlayerMovement
    public bool JumpKeyDown { get; set; }

    public void Input()
    {
        float direction = 0; //evitamos que el personaje se mueva si no se presiona ninguna tecla

        if (Raylib.IsKeyDown(KeyboardKey.A))
        {
            direction = -1;
        }
        if (Raylib.IsKeyDown(KeyboardKey.D))
        {
            direction = 1;
        }
        MoveDirection = direction;

        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        { 
            JumpPressed = true;
        }

        if (Raylib.IsKeyDown(KeyboardKey.Space))
        {
            JumpKeyDown = true;
        }

        if (Raylib.IsKeyReleased(KeyboardKey.Space))
        {
            JumpPressed = false;
            JumpKeyDown = false;
        }
    }
}
