using Raylib_cs;
using UpNUp.GameObjects.Components;
using UpNUp.GameObjects.Components.Interfaces;

namespace UpNUp.GameObjects;

public class AGameObject : IGameObject
{
    public IInputComponent InputComponent { get; set; }
    public IRenderComponent RenderComponent { get; set; }
    public IMoveComponent MoveComponent { get; set; }
    public IDamageComponent DamageComponent { get; set; }
    public LifeComponent LifeComponent { get; set; }
    public FixedGameLoop Parent { get; private set; }
    public bool IsActive { get; set; } = true;
    public AGameObject(FixedGameLoop parent)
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

    public void Initialize()
    {
    }

    public void Destroy()
    {
        IsActive = false;
    }

    public void Reset()
    {
        //throw new NotImplementedException();
    }

    //los límites del cuerpo del personaje
    public Rectangle Bounds
    {
        get
        {
            var m = MoveComponent;
            return new Rectangle(m.Position.X, m.Position.Y, m.Size, m.Size);
        }
    }
}
