using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Characters;

namespace UpNUp.GameObjects.Levels;

public class Level
{
    public List<Platform> Platforms { get; } = new List<Platform>();

    public Level()
    {
        Platforms.Add(new Platform(0, 682, 1080, 38)); //suelo
        Platforms.Add(new Platform(150, 580, 200, 16));
        Platforms.Add(new Platform(450, 480, 200, 16));
        Platforms.Add(new Platform(750, 380, 200, 16));
        Platforms.Add(new Platform(400, 280, 200, 16));
        Platforms.Add(new Platform(100, 180, 200, 16));

    }

    public void Render()
    {
        foreach (var p in Platforms) p.Render();
    }
}
