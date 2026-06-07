using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClimateControlObserver
{
    public class TemperatureSensor
    {
        private double _temperature;

        // Оголошення події за допомогою вбудованого делегата EventHandler
        public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;

        public double Temperature
        {
            get => _temperature;
            set
            {
                if (Math.Abs(_temperature - value) > 0.001) // Якщо температура дійсно змінилась
                {
                    _temperature = value;
                    OnTemperatureChanged(new TemperatureChangedEventArgs(_temperature));
                }
            }
        }

        // Метод для безпечного виклику події
        protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
        {
            TemperatureChanged?.Invoke(this, e);
        }
    }
}
