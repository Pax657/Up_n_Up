using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects.Items;
public abstract class Item : AGameObject
{
    public Player player;
    public Item(FixedGameLoop parent, Player _player, Vector2 position) : base(parent)
    { 
        player = _player;
        MoveComponent = new PlayerMovement(position, 0, 0, 0, 0, this);
        RenderComponent = new CubeRender(this, Raylib_cs.Color.Purple); //renderiza al enemigo en la pantalla
        LifeComponent = new LifeComponent(1, this);

        Console.Write("Construido");
    } 
    
    public bool ObtainItem(Player target)
    {
        if (target == null) return false;
        if (!Raylib.CheckCollisionRecs(HitBoxComponent.Bounds(), target.HitBoxComponent.Bounds())) return false;

        boostPlayer();
        Destroy();

        Console.Write("Tocado");
        return true;   
    }

    public abstract void boostPlayer();
}

