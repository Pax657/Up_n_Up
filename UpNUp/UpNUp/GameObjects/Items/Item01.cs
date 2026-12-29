using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Characters;

namespace UpNUp.GameObjects.Items
{
    internal class Item01 : Item
    {
        public Item01(FixedGameLoop parent, Player _player, Vector2 position) : base(parent, _player, position) {}

        public override void boostPlayer()
        {
            player.TemporalExtraJumpsBoost(1);
        }
    }
}
