using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels
{
    internal class Displays
    {

        private List<LevelDisplay> _displays { get; } = new List<LevelDisplay>();

        public Displays()
        {
            _displays.Add(new LevelDisplay(0, display0));
            _displays.Add(new LevelDisplay(0, display1));
        }

        public LevelDisplay getDisplay(int i)
        {
            return _displays[i];
        }

        private string[] display0 = 
        ["000000000000000000000000000",
        "0PPPPP000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000PPPPP0",
        "000000000000000000000000000",
        "000000000000PPPPPP000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "0000PPPPP000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "00000000000000000000PPPPPPP",
        "000PPPPP0000000000000000000",
        "000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display1 =
        ["000000000000000000000000000",
        "0PPPPP000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000PPPPP0",
        "000000000000000000000000000",
        "000000000000PPPPPP000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "0000PPPPP000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "00000000000000000000PPPPPPP",
        "000PPPPP0000000000000000000",
        "000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPP"];
    }
}
