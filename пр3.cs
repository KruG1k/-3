using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== КАЛЬКУЛЯТОР ===");
            Console.WriteLine("1. Сложение (+)");
            Console.WriteLine("2. Вычитание (-)");
            Console.WriteLine("3. Умножение (*)");
            Console.WriteLine("4. Деление (/)");
            Console.WriteLine("5. Возведение в степень (^)");
            Console.WriteLine("6. Квадратный корень (√)");
            Console.WriteLine("7. Остаток от деления (%)");
            Console.WriteLine("0. Выход");
            Console.Write("\nВыберите операцию (0-7): ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                // Сложение
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = num1 + num2;
                Console.WriteLine($"Результат: {num1} + {num2} = {result}");
            }
            else if (choice == "2")
            {
                // Вычитание
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = num1 - num2;
                Console.WriteLine($"Результат: {num1} - {num2} = {result}");
            }
            else if (choice == "3")
            {
                // Умножение
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = num1 * num2;
                Console.WriteLine($"Результат: {num1} * {num2} = {result}");
            }
            else if (choice == "4")
            {
                // Деление
                Console.Write("Введите делимое: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите делитель: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка: деление на ноль невозможно!");
                }
                else
                {
                    double result = num1 / num2;
                    Console.WriteLine($"Результат: {num1} / {num2} = {result}");
                }
            }
            else if (choice == "5")
            {
                // Возведение в степень
                Console.Write("Введите основание: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите степень: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                double result = Math.Pow(num1, num2);
                Console.WriteLine($"Результат: {num1} ^ {num2} = {result}");
            }
            else if (choice == "6")
            {
                // Квадратный корень
                Console.Write("Введите число: ");
                double num = Convert.ToDouble(Console.ReadLine());

                if (num < 0)
                {
                    Console.WriteLine("Ошибка: нельзя извлечь корень из отрицательного числа!");
                }
                else
                {
                    double result = Math.Sqrt(num);
                    Console.WriteLine($"Результат: √{num} = {result}");
                }
            }
            else if (choice == "7")
            {
                // Остаток от деления
                Console.Write("Введите делимое: ");
                double num1 = Convert.
ToDouble(Console.ReadLine());
                Console.Write("Введите делитель: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка: деление на ноль невозможно!");
                }
                else
                {
                    double result = num1 % num2;
                    Console.WriteLine($"Результат: {num1} % {num2} = {result}");
                }
            }
            else if (choice == "8")
            {

            }
        }
    }

}