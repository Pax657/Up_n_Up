using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components.Player;

public class PlayerDamage : AGameObjectComponent, IDamageComponent
{
    public int Damage { get; }
    public PlayerDamage(int damage, AGameObject owner) : base(owner)
    {
        Damage = damage;
    }

    public bool TryDealDamage(AGameObject target)
    {
        var move = Owner.MoveComponent;
        if (move is null || target.LifeComponent is null) return false; //si no tiene vida, ignora
        if(!Raylib.CheckCollisionRecs(Owner.HitBoxComponent.Bounds(), target.HitBoxComponent.Bounds())) return false; //si no colisionan, ignorar

        bool falling = move.VelocityY > 0;
        float feet = Owner.HitBoxComponent.Bounds().Y + Owner.HitBoxComponent.Bounds().Height; //la parte de abajo del personaje
        bool stomp = feet <= target.HitBoxComponent.Bounds().Y + target.HitBoxComponent.Bounds().Height / 2; //solo la mitad de arriba

        if (!falling && !stomp) return false;
        
        DealDamage(target.LifeComponent);
        move.Bounce(target.InputComponent.bounceForce);
        if(!target.LifeComponent.IsDead()) SoundManager.Instance.playHitEnemy();
        return true;   
    }

    public void DealDamage(LifeComponent targetLife)
    {
        targetLife.TakeDamage(Damage);
    }
}
