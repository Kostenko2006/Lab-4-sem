using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_Tracker
{
    enum OrderStatus { Pending, Processing, Completed }

    class Order
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
    }

    class ProgramEnum
    {
        public static void Run()
        {
            Order order = new Order { Id = 101, Status = OrderStatus.Processing };

            // Налаштування для збереження enum як тексту
            var options = new JsonSerializerOptions { WriteIndented = true };
            options.Converters.Add(new JsonStringEnumConverter());

            // Серіалізація
            string json = JsonSerializer.Serialize(order, options);
            Console.WriteLine("\n--- JSON з текстовим Enum ---");
            Console.WriteLine(json);

            // Десеріалізація
            Order deserializedOrder = JsonSerializer.Deserialize<Order>(json, options);
            Console.WriteLine($"Десеріалізовано замовлення #{deserializedOrder.Id}. Статус: {deserializedOrder.Status}");
        }
    }
}
