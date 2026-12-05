using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace UpNUp.GameObjects.Components;

//Vamos a leer de PlayerInput y vamos a mover al personaje
public class PlayerMovement : CharacterComponent, IMoveComponent
{
    private const float GroundY = 650; //quitar luego, es solo para probar el salto
    private float velocityY = 0;

    public Vector2 Position { get; private set; }
    public float Speed { get; set; }
    public float JumpForce { get; set; }
    public float Gravity { get; set; }
    public bool IsGrounded { get; private set; }
    public PlayerMovement(Vector2 Position, float Speed, float JumpForce, float Gravity, CharacterGameObject owner) : base(owner)
    {
        this.Position = Position;
        this.Speed = Speed;
        this.JumpForce = JumpForce;
        this.Gravity = Gravity;
    }

    public void Move(float fixedDeltaTime)
    {
        IInputComponent input = Owner.InputComponent;
        float velocityX = input.MoveDirection * Speed;

        if(input != null && input.JumpPressed){
            if (IsGrounded)
            {
                velocityY = -JumpForce; // Apply jump force
                IsGrounded = false;
            }
            input.JumpPressed = false; // Reset jump input after processing
        }

        velocityY += Gravity * fixedDeltaTime; // Apply gravity
        Position += new Vector2(velocityX, velocityY) * fixedDeltaTime;

        if(Position.Y >= GroundY) // Check for ground collision
        {
            Position = new Vector2(Position.X, GroundY);
            velocityY = 0; // Stop falling
            IsGrounded = true;
        }
    }  
}
