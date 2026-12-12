using System;
using Lab10.Domain;

namespace OOP_lab11
{
    public static class ConsoleView
    {
        public static int ReadIntNumber(string prompt, int left, int right)
        {
            bool isOk = false;
            int number = 0;
            do
            {
                if (!string.IsNullOrEmpty(prompt)) Console.WriteLine(prompt);
                try
                {
                    number = Convert.ToInt32(Console.ReadLine());
                    if (number >= left && number < right) isOk = true;
                    else Console.WriteLine($"Ошибка: введите целое число от {left} до {right - 1}.");
                }
                catch (FormatException) { Console.WriteLine("Ошибка: требуется ввести целое число!"); }
                catch (OverflowException) { Console.WriteLine("Ошибка: число выходит за пределы типа int!"); }
            } while (!isOk);
            return number;
        }

        public static double ReadDoubleNumber(string prompt, double left, double right)
        {
            bool isOk = false;
            double number = 0;
            do
            {
                if (!string.IsNullOrEmpty(prompt)) Console.WriteLine(prompt);
                try
                {
                    number = Convert.ToDouble(Console.ReadLine());
                    if (number >= left && number <= right) isOk = true;
                    else Console.WriteLine($"Ошибка: введите число от {left} до {right}.");
                }
                catch (FormatException) { Console.WriteLine("Ошибка: требуется ввести вещественное число!"); }
                catch (OverflowException) { Console.WriteLine("Ошибка: число слишком велико или мало!"); }
            } while (!isOk);
            return number;
        }

        public static string ReadString(string prompt)
        {
            string? input;
            do
            {
                Console.WriteLine(prompt);
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Ошибка: строка не может быть пустой!");
            } while (string.IsNullOrWhiteSpace(input));
            return input.Trim();
        }

        public static State CreateStateManually()
        {
            Console.WriteLine("\nВыберите тип создаваемого государства:");
            Console.WriteLine("1. Республика (Republic)");
            Console.WriteLine("2. Монархия (Monarchy)");
            Console.WriteLine("3. Королевство (Kingdom)");
            int type = ReadIntNumber("Ваш выбор (1-3):", 1, 4);

            State item = type switch
            {
                1 => new Republic(),
                2 => new Monarchy(),
                _ => new Kingdom()
            };

            item.Name = ReadString("Введите название государства:");
            item.Continent = ReadString("Введите континент:");
            item.Population = ReadIntNumber("Введите численность населения (0 - 2 000 000 000):", 0, 2_000_000_001);
            item.Area = ReadDoubleNumber("Введите площадь (0 - 50 000 000):", 0, 50_000_000);

            if (item is Republic rep)
            {
                rep.PresidentName = ReadString("Введите имя президента:");
            }
            else if (item is Kingdom king)
            {
                king.MonarchName = ReadString("Введите имя монарха:");
                king.MonarchyType = ReadString("Введите тип монархии (Абсолютная / Конституционная):");
                king.CoronationYear = ReadIntNumber("Введите год коронации (500 - 2026):", 500, 2027);
            }
            else if (item is Monarchy mon)
            {
                mon.MonarchName = ReadString("Введите имя монарха:");
                mon.MonarchyType = ReadString("Введите тип монархии (Абсолютная / Конституционная):");
            }

            return item;
        }

        public static State CreateRandomState(Random rnd)
        {
            int type = rnd.Next(1, 4);
            State item = type switch
            {
                1 => new Republic(),
                2 => new Monarchy(),
                _ => new Kingdom()
            };
            item.RandomInit();
            return item;
        }

        public static void ShowMainMenu()
        {
            Console.WriteLine("\n================ ЛАБОРАТОРНАЯ РАБОТА №11 (ВАРИАНТ 12) ================");
            Console.WriteLine("1. Задание 11.1 — Необобщенная коллекция ArrayList (System.Collections)");
            Console.WriteLine("2. Задание 11.2 — Обобщенная коллекция Stack<State> (System.Collections.Generic)");
            Console.WriteLine("3. Задание 11.3 — Тестирование производительности TestCollections (Stopwatch)");
            Console.WriteLine("4. Выход");
        }
    }
}
