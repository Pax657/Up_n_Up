using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components;

public abstract class AGameObjectComponent
{
    protected AGameObject Owner;
    protected AGameObjectComponent(AGameObject owner)
    {
        Owner = owner;
    }
}
