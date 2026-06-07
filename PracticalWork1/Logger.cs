using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalWork1
{
    public class Logger
    {
        // Поле-делегат, яке може зберігати будь-який метод, що приймає string і повертає void
        public Action<string> LogHandler;

        // Метод для виклику логування (безпечний виклик через оператор ?. )
        public void Log(string message)
        {
            LogHandler?.Invoke(message);
        }
    }
}
