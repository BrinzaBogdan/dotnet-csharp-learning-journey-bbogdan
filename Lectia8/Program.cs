using System.Runtime.Intrinsics.Arm;

namespace Lectia8;

class Program
{
    static void Main(string[] args)
    {
        Ex1Interval interval = new();
        interval.ShowInternal();

        Ex2WHile whileobj = new();
        whileobj.ShowInfiniteWhileTillZero();

        SablonPersoana persoane = new();
        persoane.ShowPersoane();


    }

    // ex 1 
    public class Ex1Interval
    {
        public void ShowInternal()
        {
            System.Console.WriteLine("Ofera-mi numarul de inceput al intervalului: ");
            var inc = int.Parse(Console.ReadLine());
            System.Console.WriteLine("Ofera-mi numarul de sfarsit al intervalului: ");
            var sf = int.Parse(Console.ReadLine());


            for (int i = inc; i <= sf; i++)
            {
                if (i % 2 == 0)
                {
                    System.Console.WriteLine($"Si acest nr e par: {i}");
                }

            }

        }

    }

    public class Ex2WHile
    {
        public void ShowInfiniteWhileTillZero()
        {
            while (true)
            {
                System.Console.WriteLine("Da-mi numarul corect: ");
                int numar = int.Parse(Console.ReadLine());

                if (numar == 0)
                {
                    System.Console.WriteLine("CORECT!");
                    break;
                }


                if (numar > 0)
                {
                    System.Console.WriteLine("Numarul e pozitiv");

                }
                else System.Console.WriteLine("NUmarul e negativ");


            }



        }
    }

    //ex3 
    internal class SablonPersoana
    {

        internal struct Persoana
        {
            public string Nume;
            public int Varsta;
            public string Ocupatie;

        }
        public void ShowPersoane()
        {

            var persoana = new List<Persoana>();
            persoana.Add(new Persoana { Nume = "Angela", Varsta = 21, Ocupatie = "Student" });
            persoana.Add(new Persoana { Nume = "Nicu", Varsta = 32, Ocupatie = "Freelancer" });
            persoana.Add(new Persoana { Nume = "Valeriu", Varsta = 55, Ocupatie = "Procuror" });

            foreach (var pers in persoana)
            {
                System.Console.WriteLine("-----------------------------------------------------");
                System.Console.WriteLine($"Numele: {pers.Nume}, Varsta: {pers.Varsta}, Ocupatie: {pers.Ocupatie}");
                System.Console.WriteLine("-----------------------------------------------------");


            }

        }

    }
}


