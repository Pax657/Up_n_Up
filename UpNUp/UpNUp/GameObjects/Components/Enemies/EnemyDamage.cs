using Raylib_cs;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components.Enemies;

public class EnemyDamage : AGameObjectComponent, IDamageComponent
{
    public int Damage { get; }

    public EnemyDamage(int damage, AGameObject owner) : base(owner)
    {
        Damage = damage;
    }
    public void DealDamage(LifeComponent targetLife)
    {
        targetLife.TakeDamage(Damage);
    }

    public bool TryDealDamage(AGameObject target)
    {
        if(target.LifeComponent is null) return false;
        if(!Raylib.CheckCollisionRecs(Owner.HitBoxComponent.Bounds(), target.HitBoxComponent.Bounds())) return false;

        DealDamage(target.LifeComponent);
        return true;
    }
}
