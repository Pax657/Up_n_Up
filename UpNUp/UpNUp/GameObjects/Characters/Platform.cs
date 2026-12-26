using Raylib_cs;

namespace UpNUp.GameObjects.Characters;

public class Platform
{
    public Rectangle Bounds { get; }

    public Platform(int x, int y, int width, int height)
    {
        Bounds = new Rectangle(x, y, width, height);
    }

    public void Render()
    {
        Raylib.DrawRectangleRec(Bounds, Color.DarkGreen); //Rec te pide meter un rectángulo y lo rellena de color
    }
}
