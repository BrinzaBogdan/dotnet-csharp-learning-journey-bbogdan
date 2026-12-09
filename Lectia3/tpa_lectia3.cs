using System;
namespace exemplu
{
    public class myClasa
    {
        public void afiseazaNumar(int Numar)
        {
            if (Numar > 0)
                Console.WriteLine("Numarul este pozitiv.");
            else
                Console.WriteLine("Numarul este negativ.");
        }
        private void CalculeazaSuma(int a, int b)
        {
            int suma = a + b;
            Console.WriteLine("Suma numerelor este: " + suma);
        }
        public static void calculeazaPRODUS(int a, int b){
            int produs = a * b;
            Console.WriteLine("Produsul numerelor este: " + produs);
        }
        private int var1;
        public string NUME;
    }


    class Program
    {
        static void Main(string[] args)
        {
            myClasa obj = new myClasa();
            obj.afiseazaNumar(10);
            obj.NUME = "Exemplu";
            Console.WriteLine(obj.NUME);
            obj.CalculeazaSuma(5, 3);
            myClasa.calculeazaPRODUS(2, 4);
            Console.ReadLine();
        }
    }
}
