using Raylib_cs;
using System.Numerics;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects.Characters;

public class BasicEnemy : CharacterGameObject
{
    public float Speed { get; set; } = 150;
    public float JumpForce { get; set; } = 0;
    private float gravity = 1500;

    public BasicEnemy(Vector2 position, FixedGameLoop parent) : base(parent)
    {
        InputComponent = new InputEnemyPatrol(this); //lee el input del enemigo
        MoveComponent = new PlayerMovement(position, Speed, JumpForce, gravity, this); //lee el input y aplica el movimiento al enemigo
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Red); //renderiza al enemigo en la pantalla
    }
}
