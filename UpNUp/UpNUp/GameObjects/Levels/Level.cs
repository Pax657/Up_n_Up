using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels;

public class Level
{
    public List<Platform> Platforms { get; } = new List<Platform>();
    private Displays displays;

    public Level()
    {
        displays = new Displays();
        string[] nivelPrueba = displays.getDisplay(0).getDisplay;
        createLevel(nivelPrueba);
    }

    public void createLevel(string[] nivel)
    {
        bool plataforma = false;
        int anchoAcumulado = 0;
        int initialPlatformX = 0;


        for (int i = 0; i < nivel.Length; i++)
        {
            char[] lineaActual = nivel[i].ToCharArray();

            Console.WriteLine(lineaActual);

            for (int j = 0; j < lineaActual.Length; j++)
            {
                if (lineaActual[j] == 'P' && plataforma == false)
                {
                    plataforma = true;
                    initialPlatformX = j;
                    anchoAcumulado += casillaMedida;
                }else if (lineaActual[j] == 'P' && plataforma == true && j < (lineaActual.Length - 1))
                {
                    anchoAcumulado += casillaMedida;
                }else if(plataforma == true)
                {
                    if (j == (lineaActual.Length - 1))
                    {
                        anchoAcumulado += casillaMedida;
                    }

                    Console.Write("aquiLlego");
                    plataforma = false;
                    Platforms.Add(new Platform(initialPlatformX*casillaMedida, (i * casillaMedida), anchoAcumulado, casillaMedida));
                    anchoAcumulado = 0;
                    initialPlatformX = 0;
                }
            }
        }
    }

    private int fixedWidth = 27;
    private int fixedHeight = 18;

    private int casillaMedida = 40;

    public void Render()
    {
        foreach (var p in Platforms) p.Render();
    }
}
