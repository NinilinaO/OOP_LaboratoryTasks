using System;
using System.Text;
using Lab10.Domain;

namespace OOP_lab11
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            bool exit = false;
            while (!exit)
            {
                ConsoleView.ShowMainMenu();
                int choice = ConsoleView.ReadIntNumber("Выберите раздел работы (1-4):", 1, 5);

                switch (choice)
                {
                    case 1:
                        Task1_ArrayList.Run();
                        break;
                    case 2:
                        Task2_GenericStack.Run();
                        break;
                    case 3:
                        RunTask3();
                        break;
                    case 4:
                        exit = true;
                        Console.WriteLine("Завершение работы программы. Нажмите любую клавишу для выхода...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void RunTask3()
        {
            int count = ConsoleView.ReadIntNumber("\nВведите количество элементов для генерации (например, 1000):", 10, 100_001);
            TestCollections tests = new TestCollections(count);
            Console.WriteLine($"Сформированы 4 коллекции по {count} элементов.");

            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- ЗАДАНИЕ 11.3: TestCollections ---");
                Console.WriteLine("1. Запустить замеры времени поиска (первый, центральный, последний, отсутствующий)");
                Console.WriteLine("2. Добавить новый элемент во все коллекции");
                Console.WriteLine("3. Удалить элемент из всех коллекций");
                Console.WriteLine("4. Назад в главное меню");

                int sub = ConsoleView.ReadIntNumber("Выберите действие (1-4):", 1, 5);
                switch (sub)
                {
                    case 1:
                        tests.MeasureSearchTimes();
                        break;
                    case 2:
                        Console.WriteLine("Введите данные нового королевства:");
                        Kingdom newK = new Kingdom();
                        newK.Name = ConsoleView.ReadString("Название:");
                        newK.Continent = ConsoleView.ReadString("Континент:");
                        newK.Population = ConsoleView.ReadIntNumber("Население:", 0, 2_000_000_001);
                        newK.Area = ConsoleView.ReadDoubleNumber("Площадь:", 0, 50_000_000);
                        newK.MonarchName = ConsoleView.ReadString("Имя монарха:");
                        newK.MonarchyType = ConsoleView.ReadString("Тип монархии:");
                        newK.CoronationYear = ConsoleView.ReadIntNumber("Год коронации:", 500, 2027);
                        tests.AddElement(newK);
                        break;
                    case 3:
                        Console.WriteLine("Введите данные королевства для удаления:");
                        Kingdom delK = new Kingdom();
                        delK.Name = ConsoleView.ReadString("Название:");
                        delK.Continent = ConsoleView.ReadString("Континент:");
                        delK.Population = ConsoleView.ReadIntNumber("Население:", 0, 2_000_000_001);
                        delK.Area = ConsoleView.ReadDoubleNumber("Площадь:", 0, 50_000_000);
                        delK.MonarchName = ConsoleView.ReadString("Имя монарха:");
                        delK.MonarchyType = ConsoleView.ReadString("Тип монархии:");
                        delK.CoronationYear = ConsoleView.ReadIntNumber("Год коронации:", 500, 2027);
                        tests.RemoveElement(delK);
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }
    }
}
