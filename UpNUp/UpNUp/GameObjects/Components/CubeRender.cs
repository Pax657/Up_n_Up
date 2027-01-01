using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects.Components;
//Esta clase se encarga de renderizar al jugador en la pantalla, cambiar por sprites
public class CubeRender : AGameObjectComponent, IRenderComponent
{
    private Color color;
    public CubeRender(AGameObject owner, Color color) : base(owner)
    {
        this.color = color;
    }
    public void Render()
    {
        if (Owner.MoveComponent is null) return; //verificamos que el MoveComponent existe
        Vector2 pos = Owner.MoveComponent.Position;
        Raylib.DrawRectangle((int)pos.X, (int)pos.Y, (int)Owner.MoveComponent.Size.X, (int)Owner.MoveComponent.Size.Y, color);
    }
}
