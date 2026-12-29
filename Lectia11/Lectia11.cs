using System.Transactions;

namespace Lectia11;

class Program
{
    static void Main(string[] args)
    {
        //ex 1 threads
        ExercitiuAccesDb ex1 = new();
        ex1.DbAcces();

        //ex 2 threads
        Ex2TransferIntreDouaConturi ex2 = new();
        ex2.Incepere();
    }
}

// public class Exercitiu1AccesControlatLaDB
// {
//     public void AccesDB()
//     {
//      List<Thread> lista = new();
//     using var cereri = new SemaphoreSlim(3, 3);
        
//         for (int n = 0; n <=7; n++)
//         {
//     Thread fir = new Thread(() => System.Console.WriteLine("X")); 
//     lista.Add(fir);
//     fir.Start();

//         }
//         foreach(var fir in lista)
//         {
//             fir.Join();
//         }
//     }
// }

public class ExercitiuAccesDb
{
    public void DbAcces()
    {
    List<Thread> lista = new();

    using var semafor = new SemaphoreSlim(3,3);

    int active = 0, maxim = 0, terminate = 0;
    object cheie = new();

    for (int n = 0; n <=7; n++)
    {
        Thread fir = new Thread(() =>
        {
            semafor.Wait();
            try
            {
                lock(cheie)
                {
                    active++;
                    if(active > maxim)
                    maxim = active;

                }
                int timp = 500;
            System.Console.WriteLine("intrat");
            Thread.Sleep(timp);
            }
        
            finally
            {
            lock(cheie)
            {
                active--;
                terminate++;
            }
                System.Console.WriteLine("Thread iese");
                semafor.Release();
            }
        });
        lista.Add(fir);
        fir.Start();
    }

    
    foreach (var fir in lista)
        {
            fir.Join();
            
        }

        System.Console.WriteLine($"Active: {active}");
        System.Console.WriteLine($"Terminate: {terminate}");
        System.Console.WriteLine($"Maxim de conexiuni active: {maxim}");
        
    }
}


public class Ex2TransferIntreDouaConturi
{
    int a = 100, b = 100, tranferuri = 0;
    object cheieA = new(), cheieB = new();

   public void DinAInB()
{
    for (int i = 0; i < 100; i++)
    {
        lock (cheieA)
        {
            lock (cheieB)
            {
                a--;
                b++;
                tranferuri++;
            }
        }
    }
}
        
    public void DinBInA()
    {
        lock(cheieA)
        {
            lock(cheieB)
            {
                
        for(int i = 0; i <100; i++)
        {
        b--;
        a++;
        tranferuri++;
        }
            }
        }
        
    }


    public void Incepere()
    {
        Thread fir1 = new Thread(DinAInB);
        Thread fir2 = new Thread(DinBInA);
        fir1.Start();
        fir2.Start();
        fir1.Join();
        fir2.Join();
        System.Console.WriteLine($"a = {a}");
        System.Console.WriteLine($"b = {b}");
        System.Console.WriteLine($"a + b = {a + b}");
        System.Console.WriteLine($"transferuri = {tranferuri}");


        
    }
}

















