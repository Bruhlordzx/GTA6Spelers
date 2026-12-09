using System;
using System.Collections.Generic;
using System.Text;

namespace GTA6Spelers
{
    internal class Missie
    {

        //porperties
        public int Beloning { get; set; }
        public string Missienaam { get; set; }
        public int Speeltijd { get; set; }

        //methodes

        public Missie(string missienaam, int speeltijd , int beloning)
        {
            Missienaam = missienaam;
            Speeltijd = speeltijd;
            Beloning = beloning;
        }


        public static string LangeOfKorteMissie(Missie missie)
        {
            string langOfKort;
            if (missie.Speeltijd >= 25)
            {
                langOfKort = "Lang";
            }
            else
            {
                langOfKort = "Kort";
            }
            return langOfKort;
        }


        public override string ToString()
        {
            return Missienaam;
        }






    }
}
