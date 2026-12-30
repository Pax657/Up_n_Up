using Raylib_cs;
using UpNUp.GameObjects.Characters.Enemies;
using UpNUp.GameObjects.Characters;

namespace UpNUp.GameObjects.Components;

public class LifeComponent : AGameObjectComponent
{
    private readonly int maxLife;
    private double invulnerableUntil; //para timear el ser invulnerable

    public float InvulnerabilityTime { get; set; } = 0.2f; //segundos ínvulnerabilidad tras recibir daño
    public bool IsInvulnerable => Raylib.GetTime() < invulnerableUntil;

    public int CurrentLife {  get; private set; }

    public LifeComponent(int startLife, AGameObject owner) : base(owner)
    {
        maxLife = startLife;
        CurrentLife = maxLife;
    }

    public bool IsDead() => CurrentLife <= 0;

    public void TakeDamage(int amount)
    {
        if (IsInvulnerable || IsDead()) return;

        CurrentLife = Math.Max(0, CurrentLife - amount);
        if (IsDead()) Owner.Destroy();
        if (IsDead() && Owner is Enemy) SoundManager.Instance.playKillEnemy();
        if (IsDead() && Owner is Characters.Player) SoundManager.Instance.playDeath();

        else MakeInvulnerable(InvulnerabilityTime);
    }

    public void MakeInvulnerable(float seconds)
    {
        invulnerableUntil = Math.Max(invulnerableUntil, Raylib.GetTime() + seconds);
    }

    public void Heal(int amount)
    {
        CurrentLife = Math.Min(maxLife, CurrentLife +  amount);
    }
}
