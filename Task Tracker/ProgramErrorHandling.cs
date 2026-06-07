using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Task_Tracker
{
    class ProgramErrorHandling
    {
        public static void Run()
        {
            // Навмисно зіпсований JSON (пропущена дужка/лапки)
            string corruptedJson = "{ \"Name\": \"Термінатор\", \"Age\": визначити_неможливо }";

            try
            {
                // Спроба десеріалізації студентської моделі
                Student student = JsonSerializer.Deserialize<Student>(corruptedJson);
            }
            catch (JsonException ex)
            {
                // Програма не падає, а виводить інформативне повідомлення
                Console.WriteLine("\n--- Обробка помилок десеріалізації ---");
                Console.WriteLine($"[ПОМИЛКА] Не вдалося прочитати JSON файл. Файл пошкоджено або має неправильний формат.");
                Console.WriteLine($"Деталі помилки для розробника: {ex.Message}");
            }
        }
    }
}
