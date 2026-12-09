using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Text;

namespace GTA6Spelers
{
    internal class Speler
    {
        //fields
        ///public List<Missie> missies = new List<Missie>();
        ///public List<Missie> 
        private List<Missie> missies;

        public List<Missie> missie
        {
            get { return missies; }
            set { missies = value; }
        }




        //properties
        public string Achternaam { get; set; }
        public string Gamertag { get; set; }
        public int Id { get; set; }
        public List<Missie> Missies { get; }
        public string VolledigeNaam { get; }
        public string Voornaam { get; set; }


        //methodes
        public Speler()
        {

        }
        public Speler(int id, string gamertag, string voornaam,string achternaam) 
        {
            Id = id;
            Gamertag = gamertag;
            Voornaam = voornaam;
            Achternaam = achternaam;
        }

        public static int AantalKorteMissies()
        {
            int aantalKorteMissies = 0;
            aantalKorteMissies = 1 + aantalKorteMissies;
            return aantalKorteMissies;
        }

        public static int AantalLangeMissies()
        {
            int aantalLangeMissies = 0;
            aantalLangeMissies = 1 + aantalLangeMissies;
            return aantalLangeMissies;
        }

        public static int AantalMissies()
        {
            int aantalMissies = 0;
            aantalMissies = AantalKorteMissies() + AantalLangeMissies();
            return aantalMissies;
        }
        public override string ToString()
        {
            return Gamertag;
        }

        public static int TotaleBeloning()
        {


            return
        }


        public static void verwijderMissie(Missie missie)
        {
            int index;
            index = Convert.ToInt32(missie.ToString().IndexOf(missie.ToString()));
            //index = missie.ToString().IndexOf(missie.ToString());
            foreach (var missie in missies)
            {
                
            }


        }

        public static void VoegmissieToe(Missie missie)
        {
                
            return 
        }

            
    }
        
}
