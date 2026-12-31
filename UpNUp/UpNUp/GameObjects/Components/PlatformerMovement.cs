using System.Numerics;
using System.Runtime.Intrinsics.X86;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Components.Interfaces;
using UpNUp.GameObjects.Levels;
namespace UpNUp.GameObjects.Components;

//Vamos a leer de PlayerInput y vamos a mover al personaje
public class PlatformerMovement : AGameObjectComponent, IMoveComponent
{
    private const float size = 30; //debe ser el mismo tamaño que en el renderer
    private float velocityY = 0;

    public Vector2 Position { get; set; }
    public float Speed { get; set; }
    public float JumpForce { get; set; }
    public float Gravity { get; set; }
    public bool IsGrounded { get; private set; }
    public float Size => size;
    public float VelocityY => velocityY;

    public bool Jumping;
    public int ExtraJumps;
    public int currentExtraJumps;

    public PlatformerMovement(Vector2 Position, float Speed, float JumpForce, float Gravity, int ExtraJumps, AGameObject owner) : base(owner)
    {
        this.Position = Position;
        this.Speed = Speed;
        this.JumpForce = JumpForce;
        this.Gravity = Gravity;
        this.ExtraJumps = ExtraJumps;
        currentExtraJumps = ExtraJumps;
    }

    public void Move(float fixedDeltaTime)
    {
        IInputComponent input = Owner.InputComponent;
        float velocityX = input.MoveDirection * Speed;

        if (input != null && input.JumpPressed)
        {
            input.JumpPressed = false;
            if (IsGrounded)
            {
                Jumping = true;
                IsGrounded = false;
            }
            else if (currentExtraJumps > 0 && !IsGrounded)
            {
                Jumping = true;
                velocityY = 0;
                currentExtraJumps -= 1;
            }
        }

        if (input != null && input.JumpKeyDown)
        {
            if (Jumping)
            {
                if (!(velocityY <= -JumpForce))
                {
                    velocityY -= 150;
                }
                else
                {
                    velocityY += 150;
                    Jumping = false;
                }
            }            
        }

        if (!input.JumpKeyDown)
        {
            if(Jumping == true)
            {
                velocityY += 150;
                Jumping = false;
            }    
        }

        velocityY += Gravity * fixedDeltaTime; //Gravedad

        //comprobamos horizontal
        Position += new Vector2(velocityX * fixedDeltaTime, 0);
        HorizontalCollision(velocityX);

        //comprobamos vectical
        Position += new Vector2(0, velocityY * fixedDeltaTime);
        VerticalCollision();
    }

    private bool Overlaps(Platform platform)
    {
        var b = platform.Bounds; //vamos a comprobar estar dentro de la plataforma
        return (Position.X < b.X + b.Width) && (Position.X + Owner.HitBoxComponent.width > b.X) && (Position.Y < b.Y + b.Height) && (Position.Y + Owner.HitBoxComponent.height > b.Y);
    }

    private void HorizontalCollision(float velocityX)
    {
        foreach (var platform in Owner.Parent.levelGenerator.Platforms)
        {
            if (!Overlaps(platform)) continue;

            var b = platform.Bounds;

            if (velocityX > 0) //de izquierda a derecha, nos pegamos a izquierda
            {
                Position = new Vector2(b.X - Owner.HitBoxComponent.width, Position.Y);
            }
            else if (velocityX < 0) //de derecha a izquierda, nos pegamos a derecha
            {
                Position = new Vector2(b.X + b.Width, Position.Y);
            }
        }

        //colisiones con el tamaño de la pantalla
        float maxX = Owner.Parent.ScreenWidth - Owner.HitBoxComponent.width;
        Position = new Vector2(Math.Clamp(Position.X, 0, maxX), Position.Y);
    }

    private void VerticalCollision()
    {
        IsGrounded = false;

        foreach (var platform in Owner.Parent.levelGenerator.Platforms)
        {
            if (!Overlaps(platform)) continue;

            var b = platform.Bounds;

            if (velocityY > 0) //si caemos, aterrizamos encima
            {
                Position = new Vector2(Position.X, b.Y - Owner.HitBoxComponent.height);
                IsGrounded = true;
                currentExtraJumps = ExtraJumps;
            }
            else if (velocityY < 0) //si nos chocamos encima, perdemos velocidadY y caemos
            {
                Position = new Vector2(Position.X, b.Y + b.Height);
            }

            velocityY = 0;
        }
    }

    public void Bounce(float force)
    {
        velocityY = -force; //negativo, va arriba
        IsGrounded = false;
    }
}

