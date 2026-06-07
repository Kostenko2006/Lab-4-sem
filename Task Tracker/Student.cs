using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Task_Tracker
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double AverageScore { get; set; }
    }

    class ProgramStudents
    {
        public static void Run()
        {
            List<Student> students = new List<Student>
        {
            new Student { Name = "Олександр", Age = 20, AverageScore = 4.8 },
            new Student { Name = "Марія", Age = 19, AverageScore = 4.5 },
            new Student { Name = "Дмитро", Age = 21, AverageScore = 3.9 },
            new Student { Name = "Анна", Age = 20, AverageScore = 5.0 },
            new Student { Name = "Іван", Age = 22, AverageScore = 4.2 }
        };

            string filePath = "students.json";

            // Серіалізація
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);

            // Десеріалізація назад
            string readJson = File.ReadAllText(filePath);
            List<Student> deserializedStudents = JsonSerializer.Deserialize<List<Student>>(readJson);

            Console.WriteLine("\n--- Дані студентів після десеріалізації ---");
            foreach (var student in deserializedStudents)
            {
                Console.WriteLine($"Ім'я: {student.Name}, Вік: {student.Age}, Сер. бал: {student.AverageScore}");
            }
        }
    }
}
