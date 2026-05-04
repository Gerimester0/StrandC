namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Furdo> furdok = new List<Furdo>();
            string[] sorok = File.ReadAllLines("furdok.txt");
            for (int i = 0; i < sorok.Length; i++)
            {
                furdok.Add(new Furdo(sorok[i]));
            }
            Console.WriteLine($"3. feladat: {furdok.Count} fürdő van a listában.");
            Console.WriteLine($"4. feladat: {furdok[0].Nev} - {furdok[0].Cim} - {furdok[0].Ar} - {furdok[0].Vizhofok}");
            Console.WriteLine($"5. feladat: {furdok[0].IRSZ()}");
            Console.WriteLine($"6. feladat: {furdok[0].Telepules()}");
        }
    }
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
