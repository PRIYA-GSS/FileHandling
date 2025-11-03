// // See https://aka.ms/new-console-template for more information

// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Text.Json;

// public class Student
// {
//     public int ID { get; set; }
//     public string Name { get; set; }
//     public double Marks { get; set; }


// }
// class Program
// {
//     static string filePath = "students.json";
//     static void Main()
//     {
//         List<Student> students = LoadData();
//         while (true)
//         {
//             Console.WriteLine("\n1. Add Student\n2. View Students\n3. Delete Student\n4. Exit");
//             string choice = Console.ReadLine();
//             switch (choice)
//             {
//                 case "1":
//                     Console.Write("ID:");
//                     int id = int.Parse(Console.ReadLine());
//                     Console.Write("Name:");
//                     string name = Console.ReadLine();
//                     Console.Write("Marks: ");
//                     double marks = double.Parse(Console.ReadLine());
//                     students.Add(new Student { ID = id, Name = name, Marks = marks });
//                     SaveData(students);
//                     break;
//                 case "2":
//                     foreach (var s in students)
//                         Console.WriteLine($"{s.ID} | {s.Name} | {s.Marks}");
//                     break;

//                 case "3":
//                     Console.Write("Enter ID to delete: ");
//                     int delId = int.Parse(Console.ReadLine());
//                     students.RemoveAll(s => s.ID == delId);
//                     SaveData(students);
//                     break;

//                 case "4":
//                     return;


//             }
//         }

//             static void SaveData(List<Student> students)
//             {
//                 string json = JsonSerializer.Serialize(students);
//                 File.WriteAllText(filePath, json);
//             }

//             static List<Student> LoadData()
//             {
//                 if (!File.Exists(filePath)) return new List<Student>();
//                 string json = File.ReadAllText(filePath);
//                 return JsonSerializer.Deserialize<List<Student>>(json);
//             }

        
//     }
   
// }