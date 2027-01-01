using Raylib_cs;
using System.Numerics;
using UpNUp.GameObjects.Components;
using UpNUp.GameObjects.Components.Player;

namespace UpNUp.GameObjects.Characters;

public class Player : AGameObject
{
    public float Speed { get; set; } = 300;
    public float JumpForce { get; set; } = 600;
    public float SizeX { get; set; } = 30;
    public float SizeY { get; set; } = 30;
    private float gravity = 1500;
    private int extraJumps { get; set; } = 2;
    private int maxLife { get; set; } = 1;
    private int maxDamage { get; set; } = 1;

    public Player(Vector2 position, FixedGameLoop parent) : base(parent)
    {
        InputComponent = new PlayerInput(this); //lee el input del jugador
        MoveComponent = new PlayerMovement(position, new Vector2(SizeX, SizeY), Speed, JumpForce, gravity, extraJumps, this); //lee el input y aplica el movimiento al jugador
        RenderComponent = new SpriteRender(this, Raylib_cs.Color.Blue, "assets/ole.png"); //renderiza al jugador en la pantalla
        LifeComponent = new LifeComponent(maxLife, this);
        DamageComponent = new PlayerDamage(maxDamage, this);
    }

    //Estas son las funciones que mejoran permanentemente las stats del personaje
    public void UpgradeSpeed(float howMuch)
    {
        Speed += howMuch;
    }

    public void UpdradeJumpForce(float howMuch)
    {
        JumpForce += howMuch;
    }

    public void UpdrageExtraJumps(int howMuch)
    {
        extraJumps += howMuch;
    }

    public void UpgradeMaxLife(int howMuch)
    {
        maxLife += howMuch;
    }

    public void UpdrageMaxDamage(int howMuch)
    {
        maxDamage += howMuch;
    }

    //Estas son las funciones que mejoran temporalmente las stats de nuestro personaje

    public void TemporalSpeedBoost(float howMuch)
    {
        MoveComponent = new PlayerMovement(this.MoveComponent.Position, new Vector2(SizeX, SizeY), Speed += howMuch, JumpForce, gravity, extraJumps, this);
    }

    public void TemporalJumpForceBoost(float howMuch)
    {
        MoveComponent = new PlayerMovement(this.MoveComponent.Position, new Vector2(SizeX, SizeY), Speed, JumpForce += howMuch, gravity, extraJumps, this);
    }

    public void TemporalExtraJumpsBoost(int howMuch)
    {
        MoveComponent = new PlayerMovement(this.MoveComponent.Position, new Vector2(SizeX, SizeY), Speed, JumpForce, gravity, extraJumps += howMuch, this);
    }

    public void TemporalMaxLifeBoost(int howMuch)
    {
        LifeComponent = new LifeComponent(maxLife += howMuch, this);
    }

    public void TemporalMaxDamageBoost(int howMuch)
    {
        DamageComponent = new PlayerDamage(maxDamage += howMuch, this);
    }

    //Resetea todo a sus valores originales

    public void ResetPlayer()
    {
        InputComponent = new PlayerInput(this); //lee el input del jugador
        MoveComponent = new PlayerMovement(this.MoveComponent.Position, new Vector2(SizeX, SizeY), Speed, JumpForce, gravity, extraJumps, this); //lee el input y aplica el movimiento al jugador
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Blue); //renderiza al jugador en la pantalla
        LifeComponent = new LifeComponent(maxLife, this);
        DamageComponent = new PlayerDamage(maxDamage, this);
    }
}
