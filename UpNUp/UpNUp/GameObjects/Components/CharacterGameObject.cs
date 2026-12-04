using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components;

public class CharacterGameObject : IGameObject
{
    public IInputComponent InputComponent { get; set; }
    public IRenderComponent RenderComponent { get; set; }
    public IMoveComponent MoveComponent { get; set; }
    public GameLoop parent { get; private set; }

    public CharacterGameObject(GameLoop Parent)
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
