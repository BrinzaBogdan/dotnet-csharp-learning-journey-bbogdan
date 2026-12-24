using System.Xml;

namespace Lectia7;

class Lectia7
{
    static void Main(string[] args)
    {
        //ex1
        StudentProgram exercitul1 = new();
        exercitul1.StudentMet();

        //ex2
        CompanyEmployees employee = new();
        employee.PopulateStruct();
        employee.CalculateMeanSalary();
        employee.ShowSalaryHigherThanAverage();


        //ex3

        ChessTable chessTable = new();
        chessTable.FormareTabla();



    
    }
}

//ex 1
public class StudentProgram
{
    public void StudentMet()
    {

    System.Console.WriteLine("Introdu numarul de studenti");
    int nrStudenti = int.Parse(Console.ReadLine());

    int[] studentGrup = new int[nrStudenti];

    System.Console.WriteLine($"Completeaza nota fiecarui student din cei {nrStudenti}: ");
    for(int i = 0; i <= nrStudenti-1; i++)
        {
            System.Console.WriteLine("Ofera-mi nota studentului:");
            int notaStudent = int.Parse(Console.ReadLine());
            studentGrup[i] = notaStudent;
    }
    foreach(int n in studentGrup)
    {
        System.Console.WriteLine($"\n{n}\n");
    }
        }

}
//ex 2
public class CompanyEmployees
{
        public struct EmployeeDetails
    {
        public string Name;
        public string Department;
        public int Salariu;
    }
    EmployeeDetails employee1 = new();
    EmployeeDetails employee2 = new();
    EmployeeDetails employee3 = new();

    public void PopulateStruct()
    {
        System.Console.WriteLine("Ofera-mi datele pentru cei 3 angajati:");
        System.Console.WriteLine("Ofera-mi datele pentru angajatul 1:");
        System.Console.WriteLine("Nume:");
        employee1.Name = (Console.ReadLine());
         System.Console.WriteLine("Departament:");
        employee1.Department = Console.ReadLine();
        System.Console.WriteLine("Salariu:");
        employee1.Salariu = int.Parse(Console.ReadLine());

        System.Console.WriteLine("Ofera-mi datele pentru angajatul 2:");
        System.Console.WriteLine("Nume:");
         employee2.Name = (Console.ReadLine());
         System.Console.WriteLine("Departament:");
        employee2.Department = Console.ReadLine();
        System.Console.WriteLine("Salariu:");
        employee2.Salariu = int.Parse(Console.ReadLine());


        System.Console.WriteLine("Ofera-mi datele pentru angajatul 3:");
        System.Console.WriteLine("Nume:");
         employee3.Name = (Console.ReadLine());
         System.Console.WriteLine("Departament:");
        employee3.Department = Console.ReadLine();
        System.Console.WriteLine("Salariu:");
        employee3.Salariu = int.Parse(Console.ReadLine());

    }
    public void CalculateMeanSalary()
    {
        int meanSalary = (employee1.Salariu + employee2.Salariu + employee3.Salariu) / 3;
        // System.Console.WriteLine($"Salariul mediu este {(employee1.Salariu + employee2.Salariu + employee3.Salariu) /3}");
        System.Console.WriteLine($"Salariul mediu este {meanSalary}.");

    }

    public void ShowSalaryHigherThanAverage()
    {
        if(((employee1.Salariu + employee2.Salariu + employee3.Salariu) / 3) > 7)
        {
        System.Console.WriteLine("Salariul e mai mare decat media.");
        }
    }


}


public class ChessTable
{
    public void FormareTabla()
    {
        int[,] tablaDeSah = new int[8, 8];

        for (int rand = 0; rand < 8; rand++)
        {
            for (int coloana = 0; coloana < 8; coloana++)
            {
                if ((rand + coloana) % 2 == 0)
                {
                    tablaDeSah[rand, coloana] = 1; // alb
                }
                else
                {
                    tablaDeSah[rand, coloana] = 0; // negru
                }

                System.Console.Write($"{tablaDeSah[rand, coloana]} ");
            }

            System.Console.WriteLine();
        }
    }
}

