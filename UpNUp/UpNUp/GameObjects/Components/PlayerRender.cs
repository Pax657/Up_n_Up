using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace UpNUp.GameObjects.Components;
//Esta clase se encarga de renderizar al jugador en la pantalla, cambiar por sprites
public class PlayerRender : CharacterComponent, IRenderComponent
{
    private const int SpriteSize = 32;
    public PlayerRender(CharacterGameObject owner) : base(owner)
    {

    }
    public void Render()
    {
        if (Owner.MoveComponent is null) return; //verificamos que el MoveComponent existe
        Vector2 pos = Owner.MoveComponent.Position;
        Raylib.DrawRectangle((int)pos.X, (int)pos.Y, SpriteSize, SpriteSize, Raylib_cs.Color.Red);
    }
}
