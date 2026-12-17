namespace Lectia5


{

    internal class Program
    {
        static void Main(string[] args)
        {
            // problema 1
            birthDateHWProblem.ReadBirthDate();

            //problema 2
            StudentProblem.Run();
            //
            
            //problema 3

            // ValueReferenceProblem.Run();


        }
    }
    // === === === === === === === pRoBlEmA 1 === === === === === === ===

    internal class birthDateHWProblem
    {
        
            public static void ReadBirthDate()
        {
            System.Console.WriteLine("Introdu te rog data de nastere in format dd.MM.yyyy.");
            var birth = DateTime.ParseExact(Console.ReadLine()!, "dd.MM.yyyy", null);
            var dateNow = DateTime.Now;

            // alta metoda -----------------------------------------------------
            //    var age = DateNow.Year - birth.Year;
            //    if (birth.Date > dateNow.AddYears(-age)) age--;
            // ----------------------------------------------------------------
            var userBirthAge = dateNow - birth;

            System.Console.WriteLine($"Ai varsta de {(int)(userBirthAge.TotalDays / 365.25)} ani.");

            
        }
    }
        // === === === === === === === sFaRsIt pRoBlEmA 1 === === === === === === ===



            // === === === === === === === pRoBlEmA 2 === === === === === === ===


            struct StudentInfo
    {
            public string Nume;
            public int Varsta;
            public string Specializare;

            public AnDeStudii AnDeStudii;


    }
            enum AnDeStudii
    {
        I = 1,
        II,
        III,
        IV,
        V,
        VI

    }
    internal class StudentProblem
    {
        public static void Run()
        {
            var student = new StudentInfo();

            System.Console.WriteLine("Nume:");
            student.Nume = Console.ReadLine()!;

            System.Console.WriteLine("Varsta:");
            student.Varsta = int.Parse(Console.ReadLine()!);

            System.Console.WriteLine("Specializarea:");
            student.Specializare = Console.ReadLine()!;

            Console.WriteLine("Anul de studii, insereaza I sau II, sau III, sau IV sau V sau VI:");
            AnDeStudii an;
            while(!Enum.TryParse(Console.ReadLine(), true,out an ) || !Enum.IsDefined(an))
            {
                Console.Write("Valoare invalida. Introdu I, II, III, IV, V sau VI: ");
            }
            student.AnDeStudii = an;

            Console.WriteLine();
            Console.WriteLine("=== Informatii student ===");
            Console.WriteLine($"Nume: {student.Nume}");
            Console.WriteLine($"Varsta: {student.Varsta}");
            Console.WriteLine($"Specializare: {student.Specializare}");
            Console.WriteLine($"Anul de studii: {student.AnDeStudii}");
        }
    }




        }
    





            // === === === === === === === sFaRsIt pRoBlEmA 2 === === === === === === ===
// === === === === === === === pRoBlEmA 3 === === === === === === ===
// struct Point
//     {
//         public int X;
//         public int Y;
//     }

//     class Circle
//     {
//         public int Radius;
//         public Point Center;
//     }

    // internal class ValueReferenceProblem
    // {
    //     public static void Run()
    //     {
    //         //value type (struct)
    //         Point p1 = new Point();
    //         p1.X = 1;
    //         p1.Y = 2;

    //         Point p2 = p1; //p2 ii copia la p1
    //         p2.X = 100;    //modific doar copia

    //         Console.WriteLine("--- Struct (tip de valoare) ---");
    //         Console.WriteLine($"p1: X = {p1.X}, Y = {p1.Y}");
    //         Console.WriteLine($"p2: X = {p2.X}, Y = {p2.Y}");

    //         // Tip de referinta (class)
    //         Circle c1 = new Circle();
    //         c1.Radius = 5;
    //         c1.Center = p1;

    //         Circle c2 = c1; //c2 pointeaza spre acelasi obiect ca c1
    //         c2.Radius = 50; //modificam prin c2 

    //         Console.WriteLine();
    //         Console.WriteLine("--- Class (tip de referinta) ---");
    //         Console.WriteLine($"c1: Radius = {c1.Radius}");
    //         Console.WriteLine($"c2: Radius = {c2.Radius}");

    //         Console.WriteLine();
    //         Console.WriteLine("Concluzie: la struct modificarea copiei NU afecteaza originalul,");
    //         Console.WriteLine("iar la class modificarea prin c2 afecteaza si c1 (acelasi obiect).");
    //     }

    //     }
    

// === === === === === === === sFaRsIt pRoBlEmA 2 === === === === === === ===



