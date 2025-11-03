using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Multi-Threaded Download Simulation ===");

        // Create multiple threads for downloads
        Thread t1 = new Thread(() => DownloadFile("User1", 5));
        Thread t2 = new Thread(() => DownloadFile("User2", 3));
        Thread t3 = new Thread(() => DownloadFile("User3", 4));

        // Start threads
        t1.Start();
        t2.Start();
        t3.Start();

        // Wait for all threads to finish
        t1.Join();
        t2.Join();
        t3.Join();

        Console.WriteLine("\nAll downloads completed!");
    }

    static void DownloadFile(string userName, int seconds)
    {
        Console.WriteLine($"{userName} started downloading...");
        for (int i = 1; i <= seconds; i++)
        {
            Console.WriteLine($"{userName}: Downloading... {i * 20}%");
            Thread.Sleep(500); // Simulate time taken for download
        }
        Console.WriteLine($"{userName} finished downloading!");
    }
}