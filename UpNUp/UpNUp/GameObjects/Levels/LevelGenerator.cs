using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Characters.Enemies;

namespace UpNUp.GameObjects.Levels
{
    public class LevelGenerator
    {
        public List<Platform> Platforms { get; } = new List<Platform>();

        public List<Enemy> Enemies { get; } = new List<Enemy>();

        private Displays displays;

        private FixedGameLoop gameLoop;

        private string[] currentDisplay;


        public LevelGenerator(FixedGameLoop gl)
        {
            displays = new Displays();
            gameLoop = gl;
            string[] nivelPrueba = displays.getDisplay(0, 0).getDisplay;
            currentDisplay = nivelPrueba;
            createLevel(nivelPrueba);
        }

        public void generateNewRandomLevel(int difficulty)
        {
            Platforms.Clear();
            Enemies.Clear();
            int dado = Random.Shared.Next(0, 2);
            createLevel(displays.getDisplay(dado, difficulty).getDisplay);
        }

        public void createLevel(string[] nivel)
        {
            bool plataforma = false;
            int anchoAcumulado = 0;
            int initialPlatformX = 0;

            currentDisplay = nivel;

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
                    }
                    else if (lineaActual[j] == 'P' && plataforma == true && j < (lineaActual.Length - 1))
                    {
                        anchoAcumulado += casillaMedida;
                    }
                    else if (plataforma == true)
                    {
                        if (j == (lineaActual.Length - 1))
                        {
                            anchoAcumulado += casillaMedida;
                        }

                        Console.Write("aquiLlego");
                        plataforma = false;
                        Platforms.Add(new Platform(initialPlatformX * casillaMedida, (i * casillaMedida), anchoAcumulado, casillaMedida));
                        anchoAcumulado = 0;
                        initialPlatformX = 0;
                    }

                    if (lineaActual[j] == 'E')
                    {
                        Enemies.Add(new BasicEnemy(new Vector2(j * casillaMedida, i * casillaMedida), gameLoop, currentDisplay));
                    }
                }
            }
        }

        public List<Enemy> getEnemies()
        {
            return Enemies;
        }

        public string[] getCurrentDisplay()
        {
            return currentDisplay;
        }

        private int fixedWidth = 27;
        private int fixedHeight = 18;

        private int casillaMedida = 40;

        public void Render()
        {
            foreach (var p in Platforms) p.Render();
        }
    }
}
