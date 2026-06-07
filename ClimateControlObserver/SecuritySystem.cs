using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClimateControlObserver
{
    public class SecuritySystem
    {
        public void OnTemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            double temp = e.Temperature;
            if (temp > 40)
            {
                Console.WriteLine("[SecuritySystem] УВАГА! Повідомлення про ПЕРЕГРІВ!");
            }
            else if (temp < 5)
            {
                Console.WriteLine("[SecuritySystem] УВАГА! Ризик ЗАМЕРЗАННЯ систем!");
            }
        }
    }
}
