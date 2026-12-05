using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Components;

public abstract class CharacterComponent
{
    protected CharacterGameObject Owner;
    protected CharacterComponent(CharacterGameObject owner)
    {
        Owner = owner;
    }
}
