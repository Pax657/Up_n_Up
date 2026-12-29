using System.Numerics;
using UpNUp.GameObjects;
using UpNUp.GameObjects.Components;

public class PlayerMovement : PlatformerMovement
{
    public PlayerMovement(Vector2 position, float speed, float jumpForce, float gravity, int ExtraJumps,AGameObject owner) : base(position, speed, jumpForce, gravity, ExtraJumps, owner) { }
}