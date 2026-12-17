using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace Lectia6
{

internal class ProcessAndFilterDiverseObjects
    {
     
        static void Main(string [] args)
        {
            // ------- ------- ------- ex 1 ------- ------- ------- 
            System.Console.WriteLine("------- ------- ------- ex 1 ------- ------- ------- ");
            var processor = new ProcessAndFilterDiverseObjects();
            object[] valori = {1,5,-2,"salut", "numaidecat",3.14};
            foreach (var valoare in valori)
            {
                processor.PFObject(valoare);
            }
            System.Console.WriteLine("------- ------- ------- ------- ------- ------- ");

            // ------- ------- ------- ------- ------- ------- ------- 
            System.Console.WriteLine("\n\n------- ------- ------- ex 2 ------- ------- ------- ");

            //------- ------- ------- ex 2 ------- ------- ------- 
            GradeEvaluation.Run();
            // ------- ------- ------- ------- ------- ------- ------- 
            System.Console.WriteLine("------- ------- ------- ------- ------- ------- ");
            System.Console.WriteLine("------- ------- ------- ex 3 ------- ------- ------- \n\n");
            var restaurant = new RestaurantMeals();
            restaurant.RunRestaurant();
            
            Console.WriteLine("------- ------- ------- ------- ------- ------- ");




        }

        //ex1
        public void PFObject(object obj)
        {
        switch(obj)
        {
            case int i:
            if(i % 2 == 0)
                    {
                        System.Console.WriteLine($"Numaru este par: {i}");
                    }
            else if (i % 2 == 1)
                    {
                        System.Console.WriteLine($"Numarul este impar: {i}");
                    }
            else
                    {
                       System.Console.WriteLine($"Numarul este impar: {i}");
                    }
            break;
            case string s:
            if(s.Length <= 5)
                    {
                        System.Console.WriteLine($"Sir scurt: {s}");
                    }
            else if(s.Length > 5 )
                    {
                        System.Console.WriteLine($"Sir lung: {s}");
                    }
            System.Console.WriteLine($"Obiectul este string: {s}");
            break;
            default:
            System.Console.WriteLine("Unknown type");
            break;

        }
        }
    }



//ex2
public class GradeEvaluation
    {
        internal static void Run()
        {
            System.Console.WriteLine("Introdu te rog nota:");
            int nota = int.Parse(Console.ReadLine());

            if(nota == 10 )
            {
                System.Console.WriteLine("Excelent");
            }
            else if(nota == 9 || nota == 8)
            {
                System.Console.WriteLine("Bun");
            }
            else if(nota == 7 || nota == 6 || nota == 5)
            {
                System.Console.WriteLine("Suficient");
            }
            else if (nota == 4 || nota == 3 || nota == 2 || nota == 1)
            {
                System.Console.WriteLine("Nesatisfacatoare");
            }
            else
            {
                System.Console.WriteLine("N-ai introdus vreo nota din baremul profului. <1-10>");
            }


        }
    }


    //ex3
    internal sealed class RestaurantMeals
    {
        public enum RestaurantProducts
        {
            supa = 1,
            caesar,
            greceasca,
            inghetata
        }
          public void RunRestaurant()
        {
            System.Console.WriteLine("=== === === === === === ===");
            System.Console.WriteLine("Meniul restaurantului");
            System.Console.WriteLine("=== === === === === === ===");
            System.Console.WriteLine("1. supa");
            System.Console.WriteLine("2. caesar");
            System.Console.WriteLine("3. greceasca");
            System.Console.WriteLine("4. inghetata");
            System.Console.WriteLine("=== === === === === === ===");
            System.Console.WriteLine("Introdu ce fel de meal ai dori din lista de mai sus");
            System.Console.WriteLine("=== === === === === === ===");
            if(!int.TryParse(Console.ReadLine(), out int numar)
             || !Enum.IsDefined(typeof(RestaurantProducts), numar))
            {
                System.Console.WriteLine("Invalid input for this menu.");
                return;
            }
            
            var product = (RestaurantProducts)numar;

            switch (product)
            {
                case RestaurantProducts.supa:
                System.Console.WriteLine("Ai selectat supa.");
                break;
                case RestaurantProducts.caesar:
                System.Console.WriteLine("Ai selectat caesar.");
                break;
                case RestaurantProducts.greceasca:
                System.Console.WriteLine("Ai selectat greceasca.");
                break;
                case RestaurantProducts.inghetata:
                System.Console.WriteLine("Ai selectat inghetata.");
                break;
                default: 
                System.Console.WriteLine("N-avem asa tip de meal.");
                break;
               
            }
            
        }
    }
        }
