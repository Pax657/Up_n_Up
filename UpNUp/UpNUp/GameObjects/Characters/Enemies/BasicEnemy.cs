using Raylib_cs;
using System.Numerics;
using UpNUp.GameObjects.Components;
using UpNUp.GameObjects.Components.Enemies;

namespace UpNUp.GameObjects.Characters.Enemies;

public class BasicEnemy : Enemy
{
    public float Speed { get; set; } = 150;
    public float JumpForce { get; set; } = 0;
    private float gravity = 1500;

    public BasicEnemy(Vector2 position, FixedGameLoop parent, string[] currentDisplay) : base(parent)
    {
        InputComponent = new EnemyInput(this, currentDisplay); //lee el input del enemigo
        MoveComponent = new PlayerMovement(position, Speed, JumpForce, gravity, 0, this); //lee el input y aplica el movimiento al enemigo
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Red); //renderiza al enemigo en la pantalla
        LifeComponent = new LifeComponent(2, this);
        DamageComponent = new EnemyDamage(1, this);
        HitBoxComponent = new HitBoxComponent(MoveComponent, 30, 30);
    }
}
