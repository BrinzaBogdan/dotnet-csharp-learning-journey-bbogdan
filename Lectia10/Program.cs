using System;
using System.IO;

namespace Lectia10;

class Program
{
    static void Main(string[] args)
    {
        //ex1
        CompareTwoFiles.ComparareDeFisiere();

        //ex2
        MoveDirectoryToNewDir movedir = new();
        movedir.changeDirectory();
    }
}

//ex1
internal class CompareTwoFiles
{
    public static void ComparareDeFisiere()
    {
    string path1 = "file1.txt";
    string path2 = "file2.txt";

        using (var writer = new StreamWriter(path1)) 
        {
            writer.WriteLine("CCNA"); 
        }

        using (var writer = new StreamWriter(path2))
        {
            writer.WriteLine("VVV"); 
        }

        using var reader1 = new StreamReader(path1);  
        using var reader2 = new StreamReader(path2);  
    
    string text1 = reader1.ReadToEnd(); 
    string text2 = reader2.ReadToEnd();

        Console.WriteLine($"file1.txt: {text1}"); 
        Console.WriteLine($"file2.txt: {text2}");

    if (text1 == text2) 
        {
            Console.WriteLine("Fisierele sunt identice."); 
        }
    else
        {
            Console.WriteLine("Fisierele sunt diferite.");
        }
    }
}

//ex2
internal class MoveDirectoryToNewDir
{
    internal void changeDirectory()
    {
        Directory.CreateDirectory("SourceFolder");            
        File.WriteAllText("SourceFolder/aa.txt", "VVV");      
        File.WriteAllText("SourceFolder/bbb.txt", "ZZZ");
        File.WriteAllText("SourceFolder/cccc.txt", "WWW");

        Directory.CreateDirectory("BackupFolder");       

        foreach (var fisier in Directory.GetFiles("SourceFolder")) 
{
    File.Move(fisier, Path.Combine("BackupFolder", Path.GetFileName(fisier)), true);
}

foreach (var fisier in Directory.GetFiles("BackupFolder")) 
{
    Console.WriteLine(Path.GetFileName(fisier));
}



    }
}