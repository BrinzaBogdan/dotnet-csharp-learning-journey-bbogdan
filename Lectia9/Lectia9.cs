using System.Runtime.Intrinsics.Arm;

class Lectia9
{
    static void Main(string[] args)
    {
        //ex1 lec9
        CalculMedieNote medie = new();
        medie.MedieNote();

        //ex2 lec9

        Authentificare authentificare = new();
        authentificare.Porneste();

        //ex3 lec9

        ProductInventory inventory = new();
        inventory.IntroduceProducts();
        inventory.CalculateStockValue();
        inventory.FindProductByName();
    }
}


//ex1 lectia9
public class CalculMedieNote
{
    public void MedieNote()
    {
        List<int> celePatruNotes = new();


        while (celePatruNotes.Count <= 3)
{
    try
    {
        System.Console.Write("Introdu o nota: ");
        int nota = CitesteNota(Console.ReadLine());
        
        celePatruNotes.Add(nota);
    }
    catch (OverflowException)
    {
        System.Console.WriteLine("Numarul depaseste intervalul tipului int");
    }
    catch (FormatException)
    {
        System.Console.WriteLine("Format invalid");
    }
    catch (InvalidGradeException ex)
    {
        System.Console.WriteLine(ex.Message);
    }
}
        
        foreach(int i in celePatruNotes)
        {
            System.Console.WriteLine($"{i}, ");
        }
            System.Console.WriteLine($"Media celor 4 note este:{(celePatruNotes[0] + celePatruNotes[1] + celePatruNotes[2] + celePatruNotes[3])/4.0}");
    }
    public int CitesteNota(string text)
{
    int nota = int.Parse(text);

    if (nota < 1 || nota > 10)
    {
        throw new InvalidGradeException("Nota este respinsa; se solicita alta valoare");
    }

    return nota;
}

    
}
public class InvalidGradeException : Exception
{
    public InvalidGradeException(string message) : base(message)
    {
        
    }
}

//ex 2 lectia9

public class Authentificare
{
    public Dictionary<string, string> dictionarCuUtilizatorii = new();

    internal void Porneste()
    {
        
       while(true)
        {
            System.Console.WriteLine(" - - - MENIU - - -");
            System.Console.WriteLine("1. - Inregistrare");
            System.Console.WriteLine("2. - Autentificare");
            System.Console.WriteLine("0. - Return");
            System.Console.WriteLine(" - - - ----- - - -");


            string optiune = Console.ReadLine();

        switch(optiune)
        {
            case "1" : System.Console.WriteLine(" - PORTALUL DE INREGISTRARE - ");
            try
            {
            Register();
            }
            catch (InvalidUsernameException ex)
                        {
                            System.Console.WriteLine(ex.Message);
                            
                        }
                        catch (UserAlreadyExistsException ex)
                        {
                            System.Console.WriteLine(ex.Message);
                            
                        }catch (InvalidPasswordException ex)
                        {
                            System.Console.WriteLine(ex.Message);
                            
                        }
            break;
            
            case "2" :
                        try
                        {
                            Authenticate();
                        }
                        catch (InvalidCredentialsException ex)
                        {
                            System.Console.WriteLine(ex.Message);
                        }
                        finally
                        {
                          System.Console.WriteLine("Incercarea de autentificare s-a incheiat");
                        }
            break;

            case "0" : return;

            default: System.Console.WriteLine("optiune gresita");
            break;

            
        }
        }
        


        

    }
    internal void Register()
    {

        System.Console.WriteLine("Ofera-mi numele utilizatorului: ");


        string utilizatorul = Console.ReadLine();

        if(string.IsNullOrWhiteSpace(utilizatorul) )
        {
            throw new InvalidUsernameException("nume invalid");
        }

        if(dictionarCuUtilizatorii.ContainsKey(utilizatorul))
        {
            throw new UserAlreadyExistsException("utilizator cu asa nume deja exista");
        }

        System.Console.WriteLine("Ofera-mi parola: ");

        string parola = Console.ReadLine();

        if(parola.Length < 8 || !parola.Any(char.IsUpper) || !parola.Any(char.IsLower) || !parola.Any(char.IsDigit) )
        {
            throw new InvalidPasswordException("Parola nu respecta regulile");
        }

        dictionarCuUtilizatorii.Add(utilizatorul,parola);
        Console.WriteLine("Inregistrare reusita");
        
        // foreach(var pereche in dictionarCuUtilizatorii)
        // {
        //     System.Console.WriteLine("=======================DICT======================");
        //     System.Console.WriteLine($"---Dictionar--- \n{pereche.Key} - {pereche.Value}");
        //     System.Console.WriteLine("=======================DICT======================");

        // }
    }
    internal void Authenticate()
    {
        Console.WriteLine("Nume utilizator: ");
    string utilizator = Console.ReadLine();

    Console.WriteLine("Parola: ");
    string parola = Console.ReadLine();

    if (!dictionarCuUtilizatorii.ContainsKey(utilizator) || dictionarCuUtilizatorii[utilizator] != parola)
    {
        throw new InvalidCredentialsException("Autentificare esuata");
    }

    Console.WriteLine("Autentificare reusita");

    }
    
    internal class InvalidUsernameException : Exception
    {
    public InvalidUsernameException(string message) : base(message)
    {
    }

    }

    internal class InvalidPasswordException : Exception
    {
        public InvalidPasswordException(string message) : base(message)
        {

        }
    }
    internal class UserAlreadyExistsException : Exception
    {
        public UserAlreadyExistsException(string message) : base(message)
        {

        }
    }
    internal class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException(string message) : base(message)
        {

        }
    }


    //ex 3 lectia9 colectia de produse
}
public class ProductInventory
{
    private Dictionary<string, (string Nume, int Cantitate, decimal Pret)> produse = new(StringComparer.OrdinalIgnoreCase);

    public void IntroduceProducts()
    {
        int numar;

        while (true)
        {
            try
            {
                Console.Write("Numarul de produse: ");
                numar = int.Parse(Console.ReadLine());

                if (numar <= 0)
                {
                    throw new InvalidProductException("Numarul trebuie sa fie mai mare ca 0.");
                }

                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Format invalid.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Numar prea mare.");
            }
            catch (InvalidProductException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        while (produse.Count < numar)
        {
            try
            {
                Console.Write("Nume: ");
                string nume = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nume))
                {
                    throw new InvalidProductException("Numele nu poate fi gol");
                }

                if (produse.ContainsKey(nume))
                {
                    throw new InvalidProductException("Produsul exista deja");
                }

                Console.Write("Cantitate: ");
                int cantitate = int.Parse(Console.ReadLine());

                if (cantitate < 0)
                {
                    throw new InvalidProductException("Cantitatea nu poate fi negativa");
                }

                Console.Write("Pret: ");
                decimal pret = decimal.Parse(Console.ReadLine());

                if (pret <= 0)
                {
                    throw new InvalidProductException("Pretul trebuie sa fie mai mare ca 0");
                }

                produse.Add(nume, (nume, cantitate, pret));
                Console.WriteLine("Produs acceptat");
            }
            catch (FormatException)
            {
                Console.WriteLine("Format invalid");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Numar prea mare sau prea mic");
            }
            catch (InvalidProductException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    public void CalculateStockValue()
    {
        decimal total = 0;

        foreach (var produs in produse.Values)
        {
            total += produs.Cantitate * produs.Pret;
        }

        Console.WriteLine($"Valoarea stocului: {total} MDL");
    }

    public void FindProductByName()
    {
        try
        {
            Console.Write("Numele produsului cautat: ");
            string nume = Console.ReadLine();

            if (!produse.ContainsKey(nume))
            {
                throw new ProductNotFoundException("Produsul nu exista");
            }

            var produs = produse[nume];
            Console.WriteLine($"{produs.Nume}, cantitate: {produs.Cantitate}, pret: {produs.Pret} MDL");
        }
        catch (ProductNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

public class InvalidProductException : Exception
{
    public InvalidProductException(string message) : base(message)
    {
    }
}

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message)
    {
    }
}