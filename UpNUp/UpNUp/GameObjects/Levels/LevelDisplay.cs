using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels
{
    internal class LevelDisplay
    {
        //Una cadena que contiene toda la información del nivel
        private string[] display;

        public LevelDisplay(string[] _display)
        {
            display = _display;
        }

        public string[] getDisplay { get { return display; } }
    }
}
