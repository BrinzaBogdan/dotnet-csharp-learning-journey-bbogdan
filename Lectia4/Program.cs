
// === === === exercitiul 1
System.Console.WriteLine("=== === === exercitiul 1");

// ex 1. Conversia temperaturilor
//

Console.WriteLine("Introdu te rog frumos o temperatura in unitatea de masura Celsius: ");

double celsiusTemp = double.Parse(Console.ReadLine());

double fahrenTemp = celsiusTemp * 9 / 5 + 32;

Console.WriteLine($"Temperatura ta din {celsiusTemp} grade Celsius este exact {fahrenTemp} grade in unitatea Fahrenheit.");


// === === === exercitiul 2
System.Console.WriteLine("=== === === exercitiul 2");

// // ex 2. Calcularea indicelui de masa corporala (IMC)
// //



Console.WriteLine("Introduceti va rog greutatea si inaltimea dvs.: ");

System.Console.WriteLine("Greutatea:");
float weight = float.Parse(Console.ReadLine());
System.Console.WriteLine("Inaltimea:");
float height = float.Parse(Console.ReadLine());

float corporalMassIndex = weight / (height * height);

System.Console.WriteLine($"Indicele de masa corporala este: {corporalMassIndex:F2}");

System.Console.WriteLine("=== === === exercitiul 3");
// === === === exercitiul 3

/* ex 3 program 
==========================================
1. care sa citeasca info ale unui angajat:
nume (string)
salariu brut (in moneda locala) (float)
rata de schimb a monedei locale raportata la dolar (double)
categoria de impozitare (int - 1 sau 2 sau 3)
==========================================
2. calculeaza salariu net in moneda locala applying impozit 
in functie de:
Categoria 1: 10% din salariul brut
Categoria 2: 20% din salariul brut
Categoria 3: 30% din salariul brut
==========================================
3. converteste salariul net in USD, folosind rata de schimb 
prestabilita si utilizand casting intre tipuri de date
//////////////////////////////////////////
4. determina daca angajatul castiga peste salariu mediu global
=> var salariuMediuGlobal = 2000 USD
if (salariuNet > salariuMediuGlobal) writeline "Peste medie", else "Sub medie"
*/
//1

System.Console.WriteLine("Ofera-mi datele despre angajat urmatoare ->");
System.Console.WriteLine("Numele: ");
 string employeeName = Console.ReadLine(); 
System.Console.WriteLine("Brut salary: ");
 float brutSalary = float.Parse(Console.ReadLine());
System.Console.WriteLine("Rata de schimb a monedei locale raportata la dolar: ");
 double localPairExchangeRate = double.Parse(Console.ReadLine());
System.Console.WriteLine("Categoria de impozitare (1,2 or 3):");
 int taxingCategory = int.Parse(Console.ReadLine());

// //2 
 double netSalary;
 double taxedCategory1 = brutSalary * 0.1;
    double netSalaryCat1 = brutSalary - taxedCategory1;

    double taxedCategory2 = brutSalary * 0.2;
    double netSalaryCat2 = brutSalary - taxedCategory2;

    double taxedCategory3 = brutSalary * 0.3;
    double netSalaryCat3 = brutSalary - taxedCategory3;

 if (taxingCategory == 1 || taxingCategory == 2 || taxingCategory == 3)
{
    if(taxingCategory == 1)
    {
        netSalary = netSalaryCat1;
    }
    else if (taxingCategory == 2)
    {
        netSalary = netSalaryCat2;
    }
    else
    {
        netSalary = netSalaryCat3;
    }
    System.Console.WriteLine($"Salariul net chel este de: {netSalary} MDL");

    // double taxedCategory1 = brutSalary * 0.1;
    // double taxedCategory2 = brutSalary * 0.2;
    // double taxedCategory3 = brutSalary * 0.3;

    // double netSalaryCategory1 = brutSalary - taxedCategory1;
    // double netSalaryCategory2 = brutSalary - taxedCategory1;
    // double netSalaryCategory3 = brutSalary - taxedCategory1;

    // double taxedCategory1 = brutSalary * 0.1;
    // double netSalaryCat1 = brutSalary - taxedCategory1;

    // double taxedCategory2 = brutSalary * 0.2;
    // double netSalaryCat2 = brutSalary - taxedCategory2;

    // double taxedCategory3 = brutSalary * 0.3;
    // double netSalaryCat3 = brutSalary - taxedCategory3;



}
    else
    {
        Console.WriteLine("CATEGORIE GRESITA! Introdu categoria 1 sau 2 sau 3 ");
        return;
    }
//3 netSalary MDL -> into USD

float conversionToUsd = (float)(netSalary / localPairExchangeRate);
System.Console.WriteLine($"Salariul convertit in dolari este de {conversionToUsd} USD");


/* 4. determina daca angajatul castiga 
peste salariu mediu global
=> var - salariuMediuGlobal = 2000 USD
if (salariuMediuGlobal > 2000) 
writeline "Peste medie", else "Sub medie"
*/

var salariuMediuGlobal = 2000;

if(conversionToUsd > salariuMediuGlobal)
{
    System.Console.WriteLine("Salariul este peste medie");
}
else
{
    System.Console.WriteLine("Salariul este sub medie");
}

// === === === exercitiul 4
System.Console.WriteLine("=== === === exercitiul 4");
/* ex4 calculator simplu
utilizatorul introducere primul si al doilea numar
solicitam sa introduca si operatia binara + sau -
utilizam tipurile de date corecte pentru stocarea nr-lor
implementam func pentru adunare si scadere
afisam la consola
*/

Console.WriteLine("Introdu te rog primul si al doilea numar ");

Console.WriteLine("Primul numar este: ");
double firstNumber = double.Parse(Console.ReadLine());

Console.WriteLine("Al doilea numar este: ");
double secondNumber = double.Parse(Console.ReadLine());

Console.WriteLine("Introdu te rog operatia binara dorita (+, -, *, /, ^): ");

string operatia = Console.ReadLine();;

char op = operatia[0];

char aritmeticOperator1 = '+';
char aritmeticOperator2 = '-';
char aritmeticOperator3 = '*';
char aritmeticOperator4 = '/';
char aritmeticOperator5 = '^';


if (op == aritmeticOperator1)
{
    System.Console.WriteLine($"Suma adunarii este = {firstNumber + secondNumber}");
}
else if (op == aritmeticOperator2)
{
    System.Console.WriteLine($"Rezultatul scaderii este = {firstNumber - secondNumber}");
}
else if (op == aritmeticOperator3)
{
    System.Console.WriteLine($"Rezultatul inmultirii este = {firstNumber * secondNumber}");
}
else if (op == aritmeticOperator4)
{
    System.Console.WriteLine($"Rezultatul impartirii este = {firstNumber / secondNumber}");
}
else if (op == aritmeticOperator5)
{
    System.Console.WriteLine($"Rezultatul ridicarii la putere a {firstNumber} la puterea a {secondNumber}-a este {Math.Pow(firstNumber,secondNumber)}");
}
else
{
    System.Console.WriteLine("NU ai introdus operatia binara corecta: +, -, *, /, ^");
}






