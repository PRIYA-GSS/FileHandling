// using System;
// using System.IO;

// class Program
// {
//     static string logFolder = "Logs";
//     static string logFile = Path.Combine(logFolder, "activity.log");

//     static void Main()
//     {
//         Directory.CreateDirectory(logFolder); // Ensure log folder exists
//         LogAction("Program started");

//         while (true)
//         {
//             Console.WriteLine("\n=== Simple Menu ===");
//             Console.WriteLine("1. Say Hello");
//             Console.WriteLine("2. Show Current Time");
//             Console.WriteLine("3. Exit");
//             Console.Write("Choose an option: ");
//             string choice = Console.ReadLine();

//             switch (choice)
//             {
//                 case "1":
//                     Console.WriteLine("Hello, User!");
//                     LogAction("User selected: Say Hello");
//                     break;

//                 case "2":
//                     Console.WriteLine($"Current Time: {DateTime.Now}");
//                     LogAction("User selected: Show Current Time");
//                     break;

//                 case "3":
//                     LogAction("Program exited");
//                     return;

//                 default:
//                     Console.WriteLine("Invalid choice.");
//                     LogAction("Invalid choice entered");
//                     break;
//             }
//         }
//     }

//     static void LogAction(string message)
//     {
//         string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
//         File.AppendAllText(logFile, logEntry + Environment.NewLine);
//     }
// }