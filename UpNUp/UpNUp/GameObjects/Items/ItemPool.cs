using System;
using System.Collections.Generic;
using System.Text;
using UpNUp.GameObjects.Components.Interfaces;
using UpNUp.GameObjects.Characters;
using System.Numerics;

namespace UpNUp.GameObjects.Items
{
    internal class ItemPool : IObjectPool<Item>
    {
        private List<Item> itemPool;
        private FixedGameLoop gameLoop;
        private Player player;

        private int totalItems = 2;

        public ItemPool(FixedGameLoop fgl, Player py)
        {
            itemPool = new List<Item>();

            gameLoop = fgl;
            player = py;

            Vector2 vector0 = new Vector2();

            //instanciamos todos los items
            itemPool.Add(new Item01(fgl, py, vector0));
            itemPool.Add(new Item02(fgl, py, vector0));

            //desactivamos todos los items por defecto
            foreach(Item item in itemPool)
            {
                item.Destroy();
            }
        }

        public Item getRandomItem(Vector2 pos)
        {
            int dado = Random.Shared.Next(0, totalItems);

            itemPool[dado].IsActive = true;
            itemPool[dado].MoveComponent.Position = pos;

            return itemPool[dado];
        }

        public Item Get(int id)
        {
            return itemPool[id];
        }

        public void Release(Item obj)
        {
            obj.Destroy();
        }
    }
}
