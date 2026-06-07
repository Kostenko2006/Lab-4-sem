using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalWork1
{
    public static class Helpers
    {
        // === Методи для Завдання 1 (Калькулятор) ===
        public static double Add(double a, double b) => a + b;
        public static double Subtract(double a, double b) => a - b;
        public static double Multiply(double a, double b) => a * b;
        public static double Divide(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException();

        // === Методи для Завдання 2 (Мультикастинг) ===
        public static void SendEmail(string message) => Console.WriteLine($"Email sent: [{message}]");
        public static void SendSMS(string message) => Console.WriteLine($"SMS sent: [{message}]");

        // === Методи для Завдання 3 (Фільтрація масиву) ===
        public static void FilterArray(int[] numbers, FilterPredicate predicate)
        {
            foreach (var num in numbers)
            {
                if (predicate(num))
                {
                    Console.Write(num + " ");
                }
            }
            Console.WriteLine();
        }

        public static bool IsEven(int number) => number % 2 == 0;
        public static bool IsGreaterThanFive(int number) => number > 5;

        // === Метод для Завдання 6 (Фабрика валідаторів з замиканням) ===
        public static Validator GetValidator(int minLength)
        {
            // Повертає лямбда-вираз, який "замикає" всередині себе параметр minLength
            return text => text.Length >= minLength;
        }
    }
}
