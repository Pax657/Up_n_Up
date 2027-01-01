using System.Numerics;
using UpNUp.GameObjects;
using UpNUp.GameObjects.Components;

public class PlayerMovement : PlatformerMovement
{
    public PlayerMovement(Vector2 position, Vector2 size, float speed, float jumpForce, float gravity, int ExtraJumps,AGameObject owner) : base(position, size, speed, jumpForce, gravity, ExtraJumps, owner) { }
}