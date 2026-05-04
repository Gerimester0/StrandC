namespace ConsoleApp4
{
    class Furdo
    {
        public string Nev { get; set; }
        public string Cim { get; set; }
        public int Ar { get; private set; }

        public int Vizhofok { get; set; }

        //Gyulai varfurdo;5700 Gyula , varfurdo u. 1.;6000;36

        public Furdo(String sor)
        {
            string[] adatok = sor.Split(';');
            Nev = adatok[0];
            Cim = adatok[1];
            Ar = int.Parse(adatok[2]);
            Vizhofok = int.Parse(adatok[3]);
        }
        public string IRSZ() 
        {
            return Cim.Split(' ')[0];
        }
        public string Telepules() 
        {
            return Cim.Split(' ')[0].Split(",")[0];
        }
    }
}
