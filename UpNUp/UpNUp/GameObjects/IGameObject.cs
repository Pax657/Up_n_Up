using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects;

public interface IGameObject
{
    public bool IsActive { get; set; }
    public void Reset();
    public void Initialize();
    public void Destroy();
    public void Input();
    public void Update(float deltaTime);
    public void FixedUpdate(float fixedDeltaTime);
    public void Render();
}
