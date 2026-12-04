using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components;

public interface IGameObject
{
    public void Input();
    public void Update(float deltaTime);
    public void FixedUpdate(float fixedDeltaTime);
    public void Render();
}
