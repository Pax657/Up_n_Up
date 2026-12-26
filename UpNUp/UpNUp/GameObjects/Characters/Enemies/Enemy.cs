using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Characters.Enemies;

public abstract class Enemy : AGameObject
{
    public Enemy(FixedGameLoop parent) : base(parent) { }
}
