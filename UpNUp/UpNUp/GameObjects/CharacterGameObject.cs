using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects;

public class CharacterGameObject : IGameObject
{
    public IInputComponent InputComponent { get; set; }
    public IRenderComponent RenderComponent { get; set; }
    public IMoveComponent MoveComponent { get; set; }
    public FixedGameLoop Parent { get; private set; }

    public CharacterGameObject(FixedGameLoop parent)
    {
        Parent = parent;
    }
    public void Input()
    {
        InputComponent?.Input();
    }

    public void Update(float deltaTime)
    { 
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        MoveComponent?.Move(fixedDeltaTime);
    }

    public void Render()
    {
        RenderComponent?.Render();
    }
}
