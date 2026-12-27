using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels
{
    internal class LevelDisplay
    {
        private int difficulty;
        private string[] display;

        public LevelDisplay(int _difficulty, string[] _display)
        {
            difficulty = _difficulty;
            display = _display;
        }

        public int getDifficulty { get { return difficulty; } }
        public string[] getDisplay { get { return display; } }
    }
}
