using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_Tracker
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Dog), "dog")]
    [JsonDerivedType(typeof(Cat), "cat")]
    abstract class Animal
    {
        public string Name { get; set; }
    }

    class Dog : Animal
    {
        public int BarkVolume { get; set; }
    }

    class Cat : Animal
    {
        public int Lives { get; set; }
    }

    class ProgramPolymorphism
    {
        public static void Run()
        {
            List<Animal> animals = new List<Animal>
        {
            new Dog { Name = "Сірко", BarkVolume = 80 },
            new Cat { Name = "Мурчик", Lives = 9 }
        };

            var options = new JsonSerializerOptions { WriteIndented = true };

            // Серіалізація
            string json = JsonSerializer.Serialize(animals, options);
            Console.WriteLine("\n--- Поліморфний JSON ---");
            Console.WriteLine(json);

            // Десеріалізація без втрати типів дочірніх класів
            List<Animal> deserializedAnimals = JsonSerializer.Deserialize<List<Animal>>(json, options);

            Console.WriteLine("Результат після відновлення:");
            foreach (var animal in deserializedAnimals)
            {
                if (animal is Dog dog)
                    Console.WriteLine($"Собака: {dog.Name}, Гучність гавкання: {dog.BarkVolume}");
                else if (animal is Cat cat)
                    Console.WriteLine($"Кіт: {cat.Name}, Кількість життів: {cat.Lives}");
            }
        }
    }
}
