using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;
using UpNUp.GameObjects.Components.Interfaces;


namespace UpNUp.GameObjects.Components;

public class HitBoxComponent
{
    public int width {get; set;}
    public int height { get; set; }
    IMoveComponent MoveComponent;

    public HitBoxComponent(IMoveComponent moveComponent, int width, int height)
    {
        MoveComponent = moveComponent;
        this.width = width;
        this.height = height;
    }

    public Rectangle Bounds()
    {   
        return new Rectangle(MoveComponent.Position.X, MoveComponent.Position.Y, width, height);        
    }
}

