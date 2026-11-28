using System;
using Lab10.Domain;

namespace Lab10.ConsoleApp
{
    public static class ConsoleView
    {
        public static int ReadIntNumber(string prompt, int left, int right)
        {
            bool isInputOk = false;
            int number = 0;

            do
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.WriteLine(prompt);

                try
                {
                    string buffer = Console.ReadLine();
                    number = Convert.ToInt32(buffer);

                    if (number >= left && number < right)
                        isInputOk = true;
                    else
                        Console.WriteLine($"Ошибка: введите число от {left} до {right - 1}.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: требуется целое число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: число слишком велико или мало.");
                }
            } while (!isInputOk);

            return number;
        }

        public static double ReadDoubleNumber(string prompt, double left, double right)
        {
            bool isInputOk = false;
            double number = 0;

            do
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.WriteLine(prompt);

                try
                {
                    string buffer = Console.ReadLine();
                    number = Convert.ToDouble(buffer);

                    if (number >= left && number < right)
                        isInputOk = true;
                    else
                        Console.WriteLine($"Ошибка: введите число от {left} до {right}.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: требуется число.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: число слишком велико или мало.");
                }
            } while (!isInputOk);

            return number;
        }

        public static string ReadString(string prompt)
        {
            Console.WriteLine(prompt);
            return Console.ReadLine();
        }

        public static void ShowMenu()
        {
            Console.WriteLine("\n========== ЛР №10 (ВАРИАНТ 12) ==========");
            Console.WriteLine("1. Создать массив государств (ДСЧ)");
            Console.WriteLine("2. Создать массив вручную (через Init)");
            Console.WriteLine("3. Запросы (RTTI: is / as / typeof)");
            Console.WriteLine("4. Сортировка по населению (IComparable)");
            Console.WriteLine("5. Сортировка по названию (IComparer)");
            Console.WriteLine("6. Клонирование объекта (ICloneable)");
            Console.WriteLine("7. Виртуальные vs невиртуальные функции");
            Console.WriteLine("8. Выход");
        }
    }
}