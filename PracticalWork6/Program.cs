using System;
using System.Threading;

class Program
{
    // --- Стан програми ---
    private static int _counter = 0;
    private static bool _paused = false;
    private static bool _running = true;

    // Масив доступних кольорів для перемикання
    private static readonly ConsoleColor[] _colors = {
        ConsoleColor.White,
        ConsoleColor.Cyan,
        ConsoleColor.Green,
        ConsoleColor.Yellow,
        ConsoleColor.Magenta
    };
    private static int _colorIndex = 0;

    // Об'єкт синхронізації для захисту спільних змінних
    private static readonly object _lock = new object();

    static void Main(string[] args)
    {
        Console.Title = "Практична робота №6 — Потоки та бінди";
        Console.CursorVisible = false;

        PrintHelp();

        // --- Фоновий потік для обробки клавіш ---
        Thread keyThread = new Thread(KeyListenerLoop)
        {
            Name = "KeyListener",
            IsBackground = true   // Завершується разом із головним потоком
        };
        keyThread.Start();

        // --- Основний потік: лічильник ---
        CounterLoop();

        Console.ResetColor();
        Console.CursorVisible = true;
        Console.WriteLine("\n[Програму завершено]");
    }

    //  Основний цикл — лічильник
    static void CounterLoop()
    {
        while (true)
        {
            bool running, paused;
            int counter;
            ConsoleColor color;

            lock (_lock)
            {
                running = _running;
                paused = _paused;
                counter = _counter;
                color = _colors[_colorIndex];
            }

            if (!running) break;

            if (!paused)
            {
                lock (_lock) { _counter++; counter = _counter; }

                Console.ForegroundColor = color;
                Console.WriteLine($"Counter: {counter}");
            }

            Thread.Sleep(1000);   // Чекаємо 1 секунду без блокування ключів
        }
    }

    //  Фоновий цикл — читання клавіш
 
    static void KeyListenerLoop()
    {
        while (true)
        {
            // ReadKey не блокує основний потік — він виконується у власному потоці
            var key = Console.ReadKey(intercept: true);  

            lock (_lock)
            {
                switch (char.ToUpper(key.KeyChar))
                {
                    case 'P':
                        _paused = !_paused;
                        PrintStatus(_paused ? "[ПАУЗА]" : "[ПРОДОВЖЕННЯ]", ConsoleColor.DarkYellow);
                        break;

                    case 'R':
                        _counter = 0;
                        PrintStatus("[СКИДАННЯ лічильника до 0]", ConsoleColor.DarkCyan);
                        break;

                    case 'C':
                        _colorIndex = (_colorIndex + 1) % _colors.Length;
                        PrintStatus($"[КОЛІР змінено на {_colors[_colorIndex]}]", _colors[_colorIndex]);
                        break;

                    case 'Q':
                        _running = false;
                        PrintStatus("[ЗАВЕРШЕННЯ програми...]", ConsoleColor.Red);
                        return;   // Виходимо з потоку
                }
            }
        }
    }

    //  Допоміжні методи виводу
    static void PrintStatus(string message, ConsoleColor color)
    {
        ConsoleColor prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine($"\n>>> {message}");
        Console.ForegroundColor = prev;
    }

    static void PrintHelp()
    {
        Console.ForegroundColor = ConsoleColor.Gray;

        Console.WriteLine("   Практична робота №6 — Потоки       ");
        Console.WriteLine("   P — Пауза / Продовження             ");
        Console.WriteLine("   R — Скинути лічильник               ");
        Console.WriteLine("   C — Змінити колір тексту            ");
        Console.WriteLine("   Q — Завершити програму              ");;
        Console.WriteLine();
        Console.ResetColor();
    }
}