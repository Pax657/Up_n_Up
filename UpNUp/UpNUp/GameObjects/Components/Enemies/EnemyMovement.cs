using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace UpNUp.GameObjects.Components.Enemies;

public class EnemyMovement : PlatformerMovement
{
    public EnemyMovement(Vector2 position, float speed, float jumpForce, float gravity, int extraJumps, AGameObject owner) : base(position, speed, jumpForce, gravity, 0, owner) { }
}
