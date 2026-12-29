using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using UpNUp.GameObjects.Characters;
using UpNUp.GameObjects.Components;

namespace UpNUp.GameObjects.Items
{
    internal class Item01 : Item
    {
        public Item01(FixedGameLoop parent, Player _player, Vector2 position) : base(parent, _player, position) {
            RenderComponent = new SpriteRender(this, Raylib_cs.Color.Purple, "assets/extraJump.png");
        }

        public override void boostPlayer()
        {
            player.TemporalExtraJumpsBoost(1);
        }
    }
}
