using System;
using System.Threading.Tasks;
using AsyncDataLibrary.Infrastructure;
using AsyncDataLibrary.Interfaces;
using AsyncDataLibrary.Models;
using AsyncDataLibrary.Repositories;
using AsyncDataLibrary.Services;

namespace ConsoleUI
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Ініціалізація інфраструктури (Створюємо фабрику/провайдер)
            var storageProvider = new FileStorageProvider("DbFiles");
            IDataSerializer serializer = new JsonDataSerializer();

            // 2. Створюємо репозиторії
            IRepository<User> userRepo = new JsonRepository<User>(storageProvider, serializer);

            // 3. Створюємо сервіси
            UserService userService = new UserService(userRepo);

            // 4. Використання UI (UI викликає методи сервісу)
            Console.WriteLine("--- Додавання користувача (Асинхронно) ---");
            User newUser = new User { Name = "Олександр", Email = "olex@example.com" };

            // UI просто викликає метод і чекає на результат
            await userService.AddUserAsync(newUser);
            Console.WriteLine("Користувача успішно збережено!");

            Console.WriteLine("\n--- Отримання списку користувачів (Асинхронно) ---");
            var users = await userService.GetAllUsersAsync();
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id} | Ім'я: {user.Name} | Email: {user.Email}");
            }
        }
    }
}