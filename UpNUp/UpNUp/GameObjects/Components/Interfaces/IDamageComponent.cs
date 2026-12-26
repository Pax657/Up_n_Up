namespace UpNUp.GameObjects.Components.Interfaces;

public interface IDamageComponent
{
    int Damage { get; }

    bool TryDealDamage(AGameObject target);
    void DealDamage(LifeComponent targetLife);
}
