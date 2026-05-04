namespace ConsoleApp4
{
    public class Furdo 
    {
        public string Nev { get; set; }
        public string Cim { get; set; }
        public int Ar { get; set; } 

        public float Vizhofok { get; set; }
        public Furdo(string nev, string cim , int ar , float vizhofok)
        {
            Nev = nev;
            Cim = cim;
            Ar = ar;
            Vizhofok = vizhofok;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
