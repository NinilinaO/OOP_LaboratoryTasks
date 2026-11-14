using System;
using System.Text;

namespace PracticalWork9_Time
{
    public class ConsoleView
    {
        // Метод безопасного ввода целого числа (защита от дурака)
        public static int ReadIntNumber(string prompt, int left, int right)
        {
            bool okInput = false;
            int number = 0;

            do
            {
                if (!string.IsNullOrEmpty(prompt))
                {
                    Console.WriteLine(prompt);
                }

                try
                {
                    string buf = Console.ReadLine();
                    number = Convert.ToInt32(buf);

                    if (number >= left && number < right)
                    {
                        okInput = true;
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка: Введите число в диапазоне от {left} до {right - 1}!");
                        okInput = false;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: Требуется ввести целое число!");
                    okInput = false;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: Число слишком велико или слишком мало!");
                    okInput = false;
                }
            } while (!okInput);

            return number;
        }

        public static void ShowMenu()
        {
            Console.WriteLine("\n================ ТЕМАТИЧЕСКОЕ МЕНЮ (ЛР №9, Вариант 12) ================");
            Console.WriteLine("1. Демонстрация Части 1 (Создание объекта Time, метод вычитания минут)");
            Console.WriteLine("2. Демонстрация Части 2 (Унарные операции, приведение типов, сравнение)");
            Console.WriteLine("3. Демонстрация Части 3 (Коллекция TimeArray и поиск минимума - Вариант 12)");
            Console.WriteLine("4. Проверка работы индексатора с исключением (ArgumentException)");
            Console.WriteLine("5. Вывести общее число созданных объектов Time");
            Console.WriteLine("6. Выход");
        }
    }
}