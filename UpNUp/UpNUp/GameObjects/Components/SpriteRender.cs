using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components;
//Esta clase se encarga de renderizar al jugador en la pantalla, cambiar por sprites
public class SpriteRender : AGameObjectComponent, IRenderComponent
{
    //TEMPORAL, ESTO HAY QUE RETOCARLO
    private Color color;

    public Texture2D sprite { get; set; }
    public SpriteRender(AGameObject owner, Color color, String _sprite) : base(owner)
    {
        sprite = Raylib.LoadTexture(_sprite);
        this.color = color;
    }
    public void Render()
    {
        if (Owner.MoveComponent is null) return; //verificamos que el MoveComponent existe
        Vector2 pos = Owner.MoveComponent.Position;
        Raylib.DrawTexture(sprite, (int)pos.X, (int)pos.Y, Raylib_cs.Color.White);
    }
}
