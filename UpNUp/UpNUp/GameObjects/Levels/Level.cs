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

    }

    public void Render()
    {
        foreach (var p in Platforms) p.Render();
    }
}
