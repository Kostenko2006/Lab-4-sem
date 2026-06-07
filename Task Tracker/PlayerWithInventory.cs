using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Task_Tracker
{
    class PlayerWithInventory
    {
        public string Name { get; set; }
        public Inventory Inventory { get; set; }
    }

    class Inventory
    {
        public List<string> Items { get; set; } = new List<string>();
    }

    class ProgramNestedObjects
    {
        public static void Run()
        {
            // Імітуємо JSON, де вручну видалили полі Inventory
            string jsonWithMissingInventory = "{ \"Name\": \"Шелдон\" }";

            PlayerWithInventory player = JsonSerializer.Deserialize<PlayerWithInventory>(jsonWithMissingInventory);

            // Опрацювання null: якщо інвентар відсутній, ініціалізуємо його за замовчуванням
            player.Inventory ??= new Inventory();

            Console.WriteLine($"\nГравець: {player.Name}");
            Console.WriteLine($"Кількість предметів в інвентарі: {player.Inventory.Items.Count}");
        }
    }
}
