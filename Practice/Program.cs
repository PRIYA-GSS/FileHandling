// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
class Program
{
    static void Main()
    {
        string fileName = "Practice.txt";
        Directory.CreateDirectory("PracticeFolder");
        string filePath = Path.Combine("PracticeFolder", fileName);
        Console.WriteLine("Enter the Name");
        string name = Console.ReadLine();
        string age = Console.ReadLine();
        string content = $"Name:{name},Age:{age}";
        File.WriteAllText(filePath, content);
        Console.WriteLine("Enter the Name");
        string name2 = Console.ReadLine();
        string age2 = Console.ReadLine();
        string content2 = $"Name : {name2}, Age:{age2}";
        File.AppendAllText(filePath,Environment.NewLine+content2);
        string[] lines = File.ReadAllLines(filePath);

        int lineCount = lines.Length;
        int wordCount = 0;

        foreach (var line in lines)
        {

            string[] words = line.Split(new char[] { ' ', ',', ':' }, StringSplitOptions.RemoveEmptyEntries);
            wordCount += words.Length;


            Console.WriteLine($"{line}");
        }
        Console.Write($"{lineCount},{wordCount}");
    }
}
