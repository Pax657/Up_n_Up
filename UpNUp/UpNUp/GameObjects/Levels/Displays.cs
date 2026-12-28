using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels
{
    internal class Displays
    {
        //Una clase que se dedica a guardar todas las cadenas de todos los niveles según su nivel de dificultad
        private List<LevelDisplay> displaysLevel0 { get; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel1 { get; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel2 { get; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel3 { get; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel4 { get; } = new List<LevelDisplay>();

        public Displays()
        {
            displaysLevel0.Add(new LevelDisplay(display0_0));
            displaysLevel0.Add(new LevelDisplay(display0_1));
        }

        public LevelDisplay getDisplay(int i, int dificultad)
        {
            switch (dificultad)
            {
                case 0:
                    if (displaysLevel0[i] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    return displaysLevel0[i];
                case 1:
                    if (displaysLevel1[i] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    return displaysLevel1[i];
                case 2:
                    if (displaysLevel2[i] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    return displaysLevel2[i];
                case 3:
                    if (displaysLevel3[i] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    return displaysLevel3[i];
                case 4:
                    if (displaysLevel4[i] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    return displaysLevel4[i];
                default:
                    return displaysLevel0[i];
            }
        }

        //El primer número indica el nivel de dificultad, el segundo el id del display
        //De este modo, el display número 5 del nivel de dificultad 3 sería así: display3_5
        private string[] display0_0 = 
        ["000000000000000000000000000",
        "0PPPPP000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000PPPPP0",
        "000000000000000000000000000",
        "000000000000PPPPPP000000000",
        "000000000000000000000000000",
        "00000E000000000000000000000",
        "0000PPPPP000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "00000000000000000000PPPPPPP",
        "000PPPPP0000000000000000000",
        "000000000000000000000000000",
        "0000000000000000000PPPPP000",
        "0000000E0000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display0_1 =
        ["00000000000000000000000000",
        "000000000000000000000000000",
        "PPP000000000000000000000000",
        "000000000000000000000000000",
        "PPPPPP000000000000000000000",
        "000000000000000000000000000",
        "00E000000000E00000000000000",
        "PPPPPPPPPPPPPPPPPPP00000000",
        "000000000000000000000000000",
        "0000000000000000000000PPPPP",
        "000000000000000000000000000",
        "PPP000000000000000PPPPPP000",
        "000000000000000000000000000",
        "0000000000000PPPPP000000000",
        "000000000000000000000000000",
        "00000000000PPPPP00000000000",
        "0000000000000000000000E0000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display_plantilla =
        ["00000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPP"];
    
    }
}
