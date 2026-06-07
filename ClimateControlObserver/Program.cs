using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClimateControlObserver
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Створення датчика температури
            TemperatureSensor sensor = new TemperatureSensor();

            // 2. Створення всіх систем
            Display display = new Display();
            AirConditioner ac = new AirConditioner();
            SecuritySystem security = new SecuritySystem();

            // 3. Підписка систем на подію
            sensor.TemperatureChanged += display.OnTemperatureChanged;
            sensor.TemperatureChanged += ac.OnTemperatureChanged;
            sensor.TemperatureChanged += security.OnTemperatureChanged;

            // 4. Послідовне встановлення кількох температур для перевірки логіки
            Console.WriteLine("--- Встановлюємо 20°C ---");
            sensor.Temperature = 20;

            Console.WriteLine("\n--- Встановлюємо 30°C ---");
            sensor.Temperature = 30;

            Console.WriteLine("\n--- Встановлюємо 3°C ---");
            sensor.Temperature = 3;

            Console.WriteLine("\n--- Встановлюємо 45°C ---");
            sensor.Temperature = 45;
        }
    }
}
