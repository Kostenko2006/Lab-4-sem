using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClimateControlObserver
{
    public class Display
    {
        public void OnTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Display] Поточна температура: {e.Temperature}°C");
        }
    }

    // КОНДИЦІОНЕР (Observer 2)
    public class AirConditioner
    {
        public void OnTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            double temp = e.Temperature;
            if (temp < 17)
            {
                Console.WriteLine("[AirConditioner] Режим: УВІМКНЕНО ОБІГРІВ");
            }
            else if (temp >= 17 && temp <= 25)
            {
                Console.WriteLine("[AirConditioner] Режим: ВИМКНЕНО");
            }
            else // temp > 25
            {
                Console.WriteLine("[AirConditioner] Режим: УВІМКНЕНО ОХОЛОДЖЕННЯ");
            }
        }
    }
}
