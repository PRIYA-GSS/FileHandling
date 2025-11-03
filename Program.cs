// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using System.Collections.Generic;
class Program
{
    static string folderName = "DairyEntries";
    static void Main()
    {
        Directory.CreateDirectory(folderName);
        while (true)
        {
            Console.WriteLine("Press 1 to create Entry");
            Console.WriteLine("Press 2 to View Entry");
            Console.WriteLine("Press 3 to Delete Entry");
            Console.WriteLine("Press 4 to List All Entries");
            Console.WriteLine("Press 5 to exit");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1: createEntry(); break;
                case 2: ViewEntry(); break;
                case 3: DeleteEntry(); break;
                case 4: ListEntries(); break;
                case 5: return;
                default:
                    Console.WriteLine("Invalid choice. Try again."); break;
            }
        }
    }
    static void createEntry()
    {
        Console.Write("Enter title");
        string title = Console.ReadLine();
        Console.Write("Enter Content");
        string content = Console.ReadLine();
        string fileName = $"{title}.txt";
        string FullPath = Path.Combine(folderName, fileName);
        try
        {
            File.WriteAllText(FullPath, content);
            Console.WriteLine($"Entry saved as {fileName}");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving Entry:{ex.Message}");
        }

    }
    static void ViewEntry()
    {
        Console.Write("Enter the FileName to View");
        string FileName = Console.ReadLine();
        string fullPath = Path.Combine(folderName, FileName);
        try
        {
            if (File.Exists(fullPath))
            {
                string content = File.ReadAllText(fullPath);
                Console.WriteLine($"Entry Content:{content}");
            }
            else
            {
                Console.WriteLine("File Not Found");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading Entry:{ex.Message}");
        }

    }
    static void DeleteEntry()
    {
        Console.Write("Enter the file Name");
        string FileName = Console.ReadLine();
        string fullPath = Path.Combine(folderName, FileName);
        try
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                Console.WriteLine("Entry Deleted");

            }
            else
            {
                Console.WriteLine("File Not Found");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting:{ex.Message}");
        }

    }
    static void ListEntries()
    {
        try
        {
            string[] files = Directory.GetFiles(folderName, "*.txt");
            Console.WriteLine("DIARY ENTRIES");
            foreach (var file in files)
            {
                Console.WriteLine(Path.GetFileName(file));
            }

        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error Listing Entries:{ex.Message}");
        }
    }
}