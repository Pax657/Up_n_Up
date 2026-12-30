using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp.GameObjects.Levels
{
    internal class Displays
    {
        //Una clase que se dedica a guardar todas las cadenas de todos los niveles según su nivel de dificultad
        private List<LevelDisplay> displaysLevel0 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel1 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel2 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel3 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> displaysLevel4 { get; set; } = new List<LevelDisplay>();

        //Los displays que ya se han usado. Los vamos guardando en arrays para que, al resetear, no haya que volver a crear todos los objetos display.
        private List<LevelDisplay> usedDisplays0 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> usedDisplays1 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> usedDisplays2 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> usedDisplays3 { get; set; } = new List<LevelDisplay>();
        private List<LevelDisplay> usedDisplays4 { get; set; } = new List<LevelDisplay>();



        public Displays()
        {
            displaysLevel0.Add(new LevelDisplay(display0_0));
            displaysLevel0.Add(new LevelDisplay(display0_1));
            displaysLevel0.Add(new LevelDisplay(display0_2));
            displaysLevel0.Add(new LevelDisplay(display0_3));
        }

        public LevelDisplay getRandomDisplay(int dificultad)
        {
            int dado;
            LevelDisplay returnValue;


            switch (dificultad)
            {
                case 0:
                    dado = Random.Shared.Next(0, displaysLevel0.Count);

                    if (displaysLevel0.Count == 0) resetDisplays(dificultad);
                    if (displaysLevel0[dado] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    returnValue = displaysLevel0[dado];
                    usedDisplays0.Add(returnValue);
                    displaysLevel0.RemoveAt(dado);

                    return returnValue;               

                case 1:
                    dado = Random.Shared.Next(0, displaysLevel1.Count);

                    if (displaysLevel1.Count == 0) resetDisplays(dificultad);
                    if (displaysLevel1[dado] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    returnValue = displaysLevel1[dado];
                    usedDisplays1.Add(returnValue);
                    displaysLevel1.RemoveAt(dado);

                    return returnValue;
                case 2:
                    dado = Random.Shared.Next(0, displaysLevel2.Count);

                    if (displaysLevel2.Count == 0) resetDisplays(dificultad);
                    if (displaysLevel2[dado] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    returnValue = displaysLevel2[dado];
                    usedDisplays2.Add(returnValue);
                    displaysLevel2.RemoveAt(dado);

                    return returnValue;
                case 3:
                    dado = Random.Shared.Next(0, displaysLevel3.Count);

                    if (displaysLevel3.Count == 0) resetDisplays(dificultad);
                    if (displaysLevel3[dado] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    returnValue = displaysLevel3[dado];
                    usedDisplays3.Add(returnValue);
                    displaysLevel3.RemoveAt(dado);

                    return returnValue;
                case 4:
                    dado = Random.Shared.Next(0, displaysLevel4.Count);

                    if (displaysLevel4.Count == 0) resetDisplays(dificultad);
                    if (displaysLevel4[dado] == null) throw new IndexOutOfRangeException("El nivel que buscas no existe");

                    returnValue = displaysLevel4[dado];
                    usedDisplays4.Add(returnValue);
                    displaysLevel4.RemoveAt(dado);

                    return returnValue;
                default:
                    return displaysLevel0[0];
            }
        }
        
        private void resetDisplays(int dificultad)
        {
            switch (dificultad)
            {
                case 0:
                    displaysLevel0 = usedDisplays0;
                    usedDisplays0 = new List<LevelDisplay>();
                    break;
                case 1:
                    displaysLevel1 = usedDisplays1;
                    usedDisplays1 = new List<LevelDisplay>();
                    break;
                case 2:
                    displaysLevel2 = usedDisplays2;
                    usedDisplays2 = new List<LevelDisplay>();
                    break;
                case 3:
                    displaysLevel3 = usedDisplays3;
                    usedDisplays3 = new List<LevelDisplay>();
                    break;
                case 4:
                    displaysLevel4 = usedDisplays4;
                    usedDisplays4 = new List<LevelDisplay>();
                    break;

            }
        }

        //El primer número indica el nivel de dificultad, el segundo el id del display
        //De este modo, el display número 5 del nivel de dificultad 3 sería así: display3_5
        private string[] display0_0 = 
        ["000000000000000000000000000000000000",
        "0PPPPP000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000PPPPP0000000000",
        "000000000000000000000000000000000000",
        "000000000000PPPPPP000000000000000000",
        "000000000000000000000000000000000000",
        "00000E000000000000000PP00000F000P000",
        "0000PPPPP000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "00000000000000000000PPPPPPP000000000",
        "000PPPPP0000000000000000000000000000",
        "000000000000000000000I00000000000000",
        "0000000000000000000PPPPP000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "0000000000000000000000000000000E0000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display0_1 =
        ["000000000000PPPPPPPPPPPPPPPPPPPPPPPP",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPPP000000000000000000PPPP000000",
        "0000000000000000000000000000000000P0",
        "00000000000000PPPPP00000000000000000",
        "0000000000000000000000000000000P0000",
        "000000000000000000000000000000000000",
        "0000000000000000000000000000000000P0",
        "000000000000000000000000000000000000",
        "0000000000000000000000000000000P0000",
        "000000000000000000000000000P00000000",
        "PPPPPPPPPPPPPPPPPPP00000000000000000",
        "0000000000000000000000PP000000000000",
        "00E000000000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPP00000000000000000",
        "000000000000000000000000000000000000",
        "00000000000000000000000PPPPPPPP00000",
        "000000000000000000000000000000000000",
        "0000000000000000000000000000000000E0",
        "000000000000000000000000000000PPPPPP",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display0_2 =
        ["PPPPPPP0000000000000000000000PPPPPPP",
        "000000000000000000E00000000000000000",
        "000000000PPPPPPPPPPPPPPPPPP000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPP0000000000000000000000PPPPPPP",
        "000000000000000000000000000000000000",
        "000000000E0000000000000000E000000000",
        "000000000PPPPPPPPPPPPPPPPPP000000000",
        "000000000000000000000000000000000000",
        "0I0000000000000000000000000000000000",
        "PPPPPPP0000000000000000000000PPPPPPP",
        "000000000000000000000000000000000000",
        "0000000000000000E0000000000000000000",
        "000000000PPPPPPPPPPPPPPPPPP000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPP0000000000000000000000PPPPPPP",
        "000000000000000000000000000000000000",
        "000000000000000000E00000000000000000",
        "000000000PPPPPPPPPPPPPPPPPP000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display0_3 =
        ["000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000F00000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "00000000000000000000000000F000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "0000000000000000000000F0000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000F00000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "00000000000000F000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "0000000000F0000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000F00000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP"];

        private string[] display_plantilla =
        ["000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "000000000000000000000000000000000000",
        "PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP"];

    }
}
