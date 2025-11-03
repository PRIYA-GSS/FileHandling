// using System;
// using System.IO;
// using System.Text.Json;

// class Program
// {
//     static void Main()
//     {
//         Dictionary<int, string> example = new Dictionary<int, string>();
//         example[1] = "mango";
//         example[2] = "apple";
//         example[3] = "banana";

//         Directory.CreateDirectory("Folder");
//         string fileName = Path.Combine("Folder", "Text");

//         string json = JsonSerializer.Serialize(example);
//         File.WriteAllText(fileName, json);

       
//         string strings = File.ReadAllText(fileName);
//         Dictionary<int,String> newmap=JsonSerializer.Deserialize<Dictionary<int,string>>(strings);
//         foreach(var item in newmap)
//         {
//             Console.WriteLine($"{item.Key} and {item.Value}");
//         }
//     }
// }