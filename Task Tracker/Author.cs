using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_Tracker
{
    class Author
    {
        public string Name { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }

    class Book
    {
        public string Title { get; set; }
        public Author Author { get; set; }
    }

    class ProgramCycles
    {
        public static void Run()
        {
            Author author = new Author { Name = "Тарас Шевченко" };
            Book book1 = new Book { Title = "Кобзар", Author = author };
            Book book2 = new Book { Title = "Гайдамаки", Author = author };

            author.Books.Add(book1);
            author.Books.Add(book2);

            // Виправлення за допомогою ReferenceHandler.IgnoreCycles
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };

            try
            {
                string json = JsonSerializer.Serialize(author, options);
                Console.WriteLine("\n--- Успішна серіалізація без циклів ---");
                Console.WriteLine(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
