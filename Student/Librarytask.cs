using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    // Book Class
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool IsAvailable { get; set; } = true;

        public override string ToString()
        {
            return $"{ID} | {Title} | {Author} | {Genre} | Available: {IsAvailable}";
        }
    }

    // User Class
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();

        public override string ToString()
        {
            return $"{UserID} | {Name} | Borrowed: {BorrowedBooks.Count}";
        }
    }

    // Library Class
    public class Library
    {
        private List<Book> books = new List<Book>();
        private List<User> users = new List<User>();
        private string dataFile = Path.Combine("LibraryFiles", "LibraryData.txt");
        private object locker = new object(); // For thread safety

        public Library()
        {
            Directory.CreateDirectory("LibraryFiles");
            LoadData();
        }

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("Book added successfully.");
            SaveData();
        }

        public void RemoveBook(int id)
        {
            var book = books.Find(b => b.ID == id);
            if (book != null)
            {
                books.Remove(book);
                Console.WriteLine("Book removed successfully.");
                SaveData();
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
        }

        public void SearchBook(string title)
        {
            var foundBooks = books.FindAll(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            if (foundBooks.Count > 0)
            {
                Console.WriteLine("\nSearch Results:");
                foreach (var book in foundBooks)
                    Console.WriteLine(book);
            }
            else
            {
                Console.WriteLine("No books found.");
            }
        }

        public void AddUser(User user)
        {
            users.Add(user);
            Console.WriteLine("User added successfully.");
            SaveData();
        }

        public void BorrowBook(int userId, int bookId)
        {
            lock (locker)
            {
                try
                {
                    var user = users.Find(u => u.UserID == userId);
                    var book = books.Find(b => b.ID == bookId);

                    if (user == null) throw new Exception("User not found.");
                    if (book == null) throw new Exception("Book not found.");
                    if (!book.IsAvailable) throw new Exception("Book is already borrowed.");

                    book.IsAvailable = false;
                    user.BorrowedBooks.Add(book);
                    Console.WriteLine($"{user.Name} borrowed '{book.Title}'.");
                    SaveData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        public void ReturnBook(int userId, int bookId)
        {
            lock (locker)
            {
                try
                {
                    var user = users.Find(u => u.UserID == userId);
                    var book = user?.BorrowedBooks.Find(b => b.ID == bookId);

                    if (user == null) throw new Exception("User not found.");
                    if (book == null) throw new Exception("Book not borrowed by user.");

                    book.IsAvailable = true;
                    user.BorrowedBooks.Remove(book);
                    Console.WriteLine($"{user.Name} returned '{book.Title}'.");
                    SaveData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        public void ListBooks()
        {
            Console.WriteLine("\nAll Books:");
            foreach (var book in books)
                Console.WriteLine(book);
        }

        private void SaveData()
        {
            using (StreamWriter writer = new StreamWriter(dataFile))
            {
                writer.WriteLine("Books:");
                foreach (var book in books)
                    writer.WriteLine($"{book.ID},{book.Title},{book.Author},{book.Genre},{book.IsAvailable}");

                writer.WriteLine("Users:");
                foreach (var user in users)
                {
                    writer.Write($"{user.UserID},{user.Name}");
                    foreach (var b in user.BorrowedBooks)
                        writer.Write($",{b.ID}");
                    writer.WriteLine();
                }
            }
        }

        private void LoadData()
        {
            if (!File.Exists(dataFile)) return;

            string[] lines = File.ReadAllLines(dataFile);
            bool readingBooks = false, readingUsers = false;

            foreach (var line in lines)
            {
                if (line == "Books:") { readingBooks = true; readingUsers = false; continue; }
                if (line == "Users:") { readingBooks = false; readingUsers = true; continue; }

                if (readingBooks)
                {
                    var parts = line.Split(',');
                    books.Add(new Book
                    {
                        ID = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        Genre = parts[3],
                        IsAvailable = bool.Parse(parts[4])
                    });
                }
                else if (readingUsers)
                {
                    var parts = line.Split(',');
                    var user = new User { UserID = int.Parse(parts[0]), Name = parts[1] };
                    for (int i = 2; i < parts.Length; i++)
                    {
                        int bookId = int.Parse(parts[i]);
                        var book = books.Find(b => b.ID == bookId);
                        if (book != null)
                        {
                            user.BorrowedBooks.Add(book);
                            book.IsAvailable = false;
                        }
                    }
                    users.Add(user);
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Library library = new Library();

            while (true)
            {
                Console.WriteLine("\n=== Library Management System ===");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Remove Book");
                Console.WriteLine("3. Search Book");
                Console.WriteLine("4. Add User");
                Console.WriteLine("5. Borrow Book (Multi-threaded)");
                Console.WriteLine("6. Return Book");
                Console.WriteLine("7. List All Books");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Book ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Enter Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter Author: ");
                        string author = Console.ReadLine();
                        Console.Write("Enter Genre: ");
                        string genre = Console.ReadLine();
                        library.AddBook(new Book { ID = id, Title = title, Author = author, Genre = genre });
                        break;

                    case "2":
                        Console.Write("Enter Book ID to remove: ");
                        int removeId = int.Parse(Console.ReadLine());
                        library.RemoveBook(removeId);
                        break;

                    case "3":
                        Console.Write("Enter title to search: ");
                        string searchTitle = Console.ReadLine();
                        library.SearchBook(searchTitle);
                        break;

                    case "4":
                        Console.Write("Enter User ID: ");
                        int userId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();
                        library.AddUser(new User { UserID = userId, Name = name });
                        break;

                    case "5":
                        Console.Write("Enter User ID: ");
                        int borrowUserId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Book ID: ");
                        int borrowBookId = int.Parse(Console.ReadLine());

                        // Multi-threaded borrow using Task
                        Task.Run(() => library.BorrowBook(borrowUserId, borrowBookId));
                        Console.WriteLine("Borrow request submitted (running in background)...");
                        break;

                    case "6":
                        Console.Write("Enter User ID: ");
                        int returnUserId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Book ID: ");
                        int returnBookId = int.Parse(Console.ReadLine());
                        library.ReturnBook(returnUserId, returnBookId);
                        break;

                    case "7":
                        library.ListBooks();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}