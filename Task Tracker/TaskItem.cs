using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Task_Tracker
{
    class TaskItem
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }

    class ProgramTaskTracker
    {
        private static string filePath = "tasks.json";
        private static List<TaskItem> tasks = new List<TaskItem>();
        private static JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        public static void Run()
        {
            // Завантаження стану при запуску
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
                Console.WriteLine("Стан програми успішно відновлено!");
            }

            while (true)
            {
                Console.WriteLine("\n--- TASK TRACKER ---");
                Console.WriteLine("1. Додати задачу");
                Console.WriteLine("2. Змінити статус задачі");
                Console.WriteLine("3. Переглянути список задач");
                Console.WriteLine("4. Вийти з програми");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть назву задачі: ");
                        string title = Console.ReadLine();
                        tasks.Add(new TaskItem { Title = title, IsCompleted = false });
                        break;

                    case "2":
                        ShowTasks();
                        Console.Write("Введіть номер задачі для зміни статусу: ");
                        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
                        {
                            tasks[index - 1].IsCompleted = !tasks[index - 1].IsCompleted;
                            Console.WriteLine("Статус змінено!");
                        }
                        break;

                    case "3":
                        ShowTasks();
                        break;

                    case "4":
                        // Серіалізація при виході
                        string jsonString = JsonSerializer.Serialize(tasks, options);
                        File.WriteAllText(filePath, jsonString);
                        Console.WriteLine("Дані збережено. Бувай!");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }

        private static void ShowTasks()
        {
            if (tasks.Count == 0) Console.WriteLine("Список порожній.");
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. [{(tasks[i].IsCompleted ? "X" : " ")}] {tasks[i].Title}");
            }
        }
    }
}
