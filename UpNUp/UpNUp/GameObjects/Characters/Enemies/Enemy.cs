using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Characters.Enemies;

public abstract class Enemy : CharacterGameObject
{
    public Enemy(FixedGameLoop parent) : base(parent) { }
}
