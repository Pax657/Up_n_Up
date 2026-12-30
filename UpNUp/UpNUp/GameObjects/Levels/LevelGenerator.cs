using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Characters.Enemies;
using UpNUp.GameObjects.Items;

namespace UpNUp.GameObjects.Levels
{
    public class LevelGenerator
    {
        public List<Platform> Platforms { get; } = new List<Platform>();

        public List<Enemy> Enemies { get; } = new List<Enemy>();
        public Item item;
        

        private Displays displays;

        private FixedGameLoop gameLoop;

        private string[] currentDisplay;
        private Player player;

        //Número de items existentes
        private int totalItems = 2;


        public LevelGenerator(FixedGameLoop gl, Player _player)
        {
            displays = new Displays();
            gameLoop = gl;
            player = _player;

            string[] nivelPrueba = displays.getDisplay(0, 0).getDisplay;
            
            currentDisplay = nivelPrueba;
            createLevel(nivelPrueba);
        }

        public void generateNewRandomLevel(int difficulty)
        {
            Platforms.Clear();
            Enemies.Clear();
            
            if(item!=null) item.Destroy();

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
                        
                        plataforma = false;
                        Platforms.Add(new Platform(initialPlatformX * casillaMedida, (i * casillaMedida), anchoAcumulado, casillaMedida));
                        anchoAcumulado = 0;
                        initialPlatformX = 0;
                    }

                    if (lineaActual[j] == 'E')
                    {
                        Enemies.Add(new BasicEnemy(new Vector2(j * casillaMedida, i * casillaMedida), gameLoop, currentDisplay));
                    } else if (lineaActual[j] == 'F')
                    {
                        Enemies.Add(new FlyEnemy(new Vector2(j * casillaMedida, i * casillaMedida), gameLoop, currentDisplay));
                    }

                    if (lineaActual[j] == 'I')
                    {
                        //Se decide si creamos item o no
                        int dado = Random.Shared.Next(0, 5);
                        if(dado == 1)
                        {
                            item = GenerateRandomItem(new Vector2(j * casillaMedida, i * casillaMedida));
                        }
                    }
                }
            }
        }

        private Item GenerateRandomItem(Vector2 pos)
        {
            int dado = Random.Shared.Next(1, totalItems+1);

            switch (dado)
            {
                case 1:
                    return new Item01(gameLoop, player, pos);
                case 2:
                    return new Item02(gameLoop, player, pos);
                default:
                    return new Item01(gameLoop, player, pos);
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

        private int fixedWidth = 34;
        private int fixedHeight = 24;

        private int casillaMedida = 30;

        public void Render()
        {
            foreach (var p in Platforms) p.Render();     

            if (item != null && item.IsActive) item.Render();
        }

        //Mover a Torre
        public void Update()
        {
            if (item != null)
            {
                if (item.IsActive) item.ObtainItem(player);
            }
        }

    }
}
