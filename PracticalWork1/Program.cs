using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalWork1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування консолі для коректного відображення українського тексту
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // =================================================================
            // ЗАВДАННЯ 1: Калькулятор (Базове розуміння)
            // =================================================================
            Console.WriteLine("--- Завдання 1: Калькулятор ---");
            // Створюємо змінну типу нашого делегата
            MathOperation op;

            // Почергово присвоюємо різні методи з класу Helpers та викликаємо їх
            op = Helpers.Add;
            Console.WriteLine($"Додавання (10 + 5) = {op(10, 5)}");

            op = Helpers.Subtract;
            Console.WriteLine($"Віднімання (10 - 5) = {op(10, 5)}");

            op = Helpers.Multiply;
            Console.WriteLine($"Множення (10 * 5) = {op(10, 5)}");

            op = Helpers.Divide;
            Console.WriteLine($"Ділення (10 / 5) = {op(10, 5)}");


            // =================================================================
            // ЗАВДАННЯ 2: Мультикастинг (Ланцюжок викликів)
            // =================================================================
            Console.WriteLine("\n--- Завдання 2: Мультикастинг ---");
            // Ініціалізуємо делегат першим методом
            NotificationHandler notifier = Helpers.SendEmail;
            // Додаємо другий метод до ланцюжка за допомогою оператора +=
            notifier += Helpers.SendSMS;

            // Викликаємо делегат ОДИН раз — спрацьовують обидва методи сповіщення
            notifier("Ваш баланс поповнено!");


            // =================================================================
            // ЗАВДАННЯ 3: Фільтрація списку (Делегат як параметр)
            // =================================================================
            Console.WriteLine("\n--- Завдання 3: Фільтрація списку ---");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // 1. Передаємо класичний метод як делегат для пошуку парних чисел
            Console.Write("Парні числа: ");
            Helpers.FilterArray(numbers, Helpers.IsEven);

            // 2. Передаємо метод для пошуку чисел більше 5
            Console.Write("Числа більше 5: ");
            Helpers.FilterArray(numbers, Helpers.IsGreaterThanFive);

            // 3. Додатково: Використовуємо лямбда-вираз для пошуку непарних чисел
            Console.Write("Непарні числа (лямбда): ");
            Helpers.FilterArray(numbers, n => n % 2 != 0);


            // =================================================================
            // ЗАВДАННЯ 4: Використання стандартних делегатів (Func та Action)
            // =================================================================
            Console.WriteLine("\n--- Завдання 4: Стандартні делегати ---");

            // 1. Переписуємо Завдання 1 за допомогою вбудованого Func<T1, T2, TResult>
            Func<double, double, double> genericCalc = Helpers.Add;
            Console.WriteLine($"Func Додавання: {genericCalc(15, 25)}");

            // 2. Фільтрація списку імен за допомогою вбудованого методу FindAll та Predicate<T>
            List<string> students = new List<string> { "Олександр", "Марія", "Олена", "Дмитро", "Ольга" };

            // Лямбда-вираз виступає в ролі Predicate<string>
            List<string> filteredStudents = students.FindAll(name => name.StartsWith("О"));
            Console.WriteLine($"Імена на літеру 'О': {string.Join(", ", filteredStudents)}");


            // =================================================================
            // ЗАВДАННЯ 5: Логування (Практичний кейс)
            // =================================================================
            Console.WriteLine("\n--- Завдання 5: Логування ---");
            Logger logger = new Logger();

            // Налаштовуємо логер виводити повідомлення у звичайному форматі в консоль
            logger.LogHandler = message => Console.WriteLine($"[КОНСОЛЬНИЙ ЛОГ]: {message}");
            logger.Log("Система працює в штатному режимі.");

            // Змінюємо поведінку об'єкта логера «на льоту» (тепер текст буде у верхньому регістрі)
            logger.LogHandler = message => Console.WriteLine($"[УВАГА]: {message.ToUpper()}");
            logger.Log("виявлено незареєстровану спробу доступу!");


            // =================================================================
            // ЗАВДАННЯ 6: Динамічний валідатор тексту
            // =================================================================
            Console.WriteLine("\n--- Завдання 6: Динамічний валідатор ---");

            // Створюємо валідатор для пароля (мінімум 8 символів)
            Validator passwordValidator = Helpers.GetValidator(8);
            // Створюємо валідатор для логіна (мінімум 3 символи)
            Validator loginValidator = Helpers.GetValidator(3);

            // Тестові дані користувача
            string userLogin = "Al";
            string userPassword = "secretPassword123";

            // Перевірка
            Console.WriteLine($"Чи валідний логін '{userLogin}'? {loginValidator(userLogin)}");
            Console.WriteLine($"Чи валідний пароль '{userPassword}'? {passwordValidator(userPassword)}");

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}