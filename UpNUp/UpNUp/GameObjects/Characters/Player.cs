using Raylib_cs;
using System.Numerics;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects.Characters;

public class Player : CharacterGameObject
{
    public float Speed { get; set; } = 300;
    public float JumpForce { get; set; } = 600;
    private float gravity = 1500;

    public Player(Vector2 position, FixedGameLoop parent) : base(parent)
    {
        InputComponent = new PlayerInput(this); //lee el input del jugador
        MoveComponent = new PlayerMovement(position, Speed, JumpForce, gravity, this); //lee el input y aplica el movimiento al jugador
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Blue); //renderiza al jugador en la pantalla
    }
}
