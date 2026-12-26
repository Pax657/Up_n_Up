namespace UpNUp.GameObjects.Components;

public interface IDamageComponent
{
    int Damage { get; }

    bool TryDealDamage(AGameObject target);
    void DealDamage(LifeComponent targetLife);
}
