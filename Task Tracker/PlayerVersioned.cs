using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Task_Tracker
{
    class PlayerVersioned
    {
        public string Name { get; set; }
        public int Level { get; set; } = 1; // Задаємо дефолтне значення для нових гравців
    }

    class ProgramVersioning
    {
        public static void Run()
        {
            // Старий JSON, де немає поля Level
            string oldJson = "{ \"Name\": \"Нео\" }";

            // Читаємо в нову модель
            PlayerVersioned player = JsonSerializer.Deserialize<PlayerVersioned>(oldJson);

            Console.WriteLine("\n--- Версійність моделей ---");
            Console.WriteLine($"Ім'я: {player.Name}, Рівень (взято за замовчуванням): {player.Level}");
        }
    }
}
