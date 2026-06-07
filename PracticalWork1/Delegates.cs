using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalWork1
{
    // Завдання 1: Делегат для математичних операцій (приймає два double, повертає double)
    public delegate double MathOperation(double a, double b);

    // Завдання 2: Делегат для системи сповіщень (приймає рядок, нічого не повертає)
    public delegate void NotificationHandler(string message);

    // Завдання 3: Делегат-предикат для фільтрації чисел
    public delegate bool FilterPredicate(int number);

    // Завдання 6: Делегат для динамічної валідації тексту
    public delegate bool Validator(string text);
}
