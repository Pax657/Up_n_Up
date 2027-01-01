using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Components;
using UpNUp.GameObjects.Components.Enemies;

namespace UpNUp.GameObjects.Characters.Enemies;

public class FlyEnemy : Enemy
{
    public float Speed { get; set; } = 180;
    public float JumpForce { get; set; } = 0;
    public float SizeX { get; set; } = 30;
    public float SizeY { get; set; } = 30;
    private float gravity = 0;

    public FlyEnemy(Vector2 position, FixedGameLoop parent, string[] currentDisplay) : base(parent)
    {
        InputComponent = new FlyEnemyInput(this, currentDisplay); //lee el input del enemigo
        MoveComponent = new PlayerMovement(position, new Vector2(SizeX, SizeY), Speed, JumpForce, gravity, 0, this); //lee el input y aplica el movimiento al enemigo
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Yellow); //renderiza al enemigo en la pantalla
        LifeComponent = new LifeComponent(100000, this);
        DamageComponent = new EnemyDamage(1, this);
    }
}
