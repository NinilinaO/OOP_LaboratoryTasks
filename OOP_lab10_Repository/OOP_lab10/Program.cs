using Lab10.Domain;
using System;
using System.Text;

namespace Lab10.ConsoleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            StateArray states = null;
            bool isExit = false;

            while (!isExit)
            {
                ConsoleView.ShowMenu();
                int choice = ConsoleView.ReadIntNumber("Выберите пункт (1–8):", 1, 9);

                switch (choice)
                {
                    case 1:
                        states = CreateRandomStates();
                        Console.WriteLine("\nСгенерированный массив:");
                        states.Print();
                        break;

                    case 2:
                        states = CreateManualStates();
                        Console.WriteLine("\nСозданный вручную массив:");
                        states.Print();
                        break;

                    case 3:
                        if (IsEmpty(states)) break;
                        RunQueries(states);
                        break;

                    case 4:
                        if (IsEmpty(states)) break;
                        SortByPopulation(states);
                        break;

                    case 5:
                        if (IsEmpty(states)) break;
                        SortByNameDemo(states);
                        break;

                    case 6:
                        if (IsEmpty(states)) break;
                        CloneDemo(states);
                        break;

                    case 7:
                        if (IsEmpty(states)) break;
                        VirtualNonVirtualDemo(states);
                        break;

                    case 8:
                        isExit = true;
                        Console.WriteLine("Завершение работы. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static bool IsEmpty(StateArray states)
        {
            if (states == null || states.Length == 0)
            {
                Console.WriteLine("Сначала создайте массив (пункты 1 или 2).");
                return true;
            }

            return false;
        }

        // ДСЧ — гарантированно все 3 типа в массиве
        private static StateArray CreateRandomStates()
        {
            int size = ConsoleView.ReadIntNumber("Введите количество государств (3–20):", 3, 21);
            var arr = new State[size];

            // Первые три элемента — по одному каждого типа
            var republic = new Republic();
            republic.RandomInit();
            arr[0] = republic;

            var monarchy = new Monarchy();
            monarchy.RandomInit();
            arr[1] = monarchy;

            var kingdom = new Kingdom();
            kingdom.RandomInit();
            arr[2] = kingdom;

            // Остальные — случайный тип
            var rnd = new Random();
            for (int i = 3; i < size; i++)
            {
                switch (rnd.Next(3))
                {
                    case 0:
                        var r = new Republic();
                        r.RandomInit();
                        arr[i] = r;
                        break;
                    case 1:
                        var m = new Monarchy();
                        m.RandomInit();
                        arr[i] = m;
                        break;
                    case 2:
                        var k = new Kingdom();
                        k.RandomInit();
                        arr[i] = k;
                        break;
                }
            }

            return new StateArray(arr);
        }

        // Ручное создание через Init()
        private static StateArray CreateManualStates()
        {
            int size = ConsoleView.ReadIntNumber("Сколько объектов ввести (1–10):", 1, 11);
            var arr = new State[size];

            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"\n--- Объект {i + 1} ---");
                Console.WriteLine("Тип: 1 — Республика, 2 — Монархия, 3 — Королевство");
                int type = ConsoleView.ReadIntNumber("", 1, 4);

                State state;
                switch (type)
                {
                    case 1: state = new Republic(); break;
                    case 2: state = new Monarchy(); break;
                    default: state = new Kingdom(); break;
                }

                state.Init();
                arr[i] = state;
            }

            return new StateArray(arr);
        }

        private static void RunQueries(StateArray states)
        {
            var arr = states.ToArray();

            Console.WriteLine("\n--- ЗАПРОС 1 (is): Монархии на заданном континенте ---");
            string continent = ConsoleView.ReadString("Введите континент:");
            var monarchies = QueryProcessor.FindMonarchiesByContinent(arr, continent);
            Console.WriteLine(monarchies.Count == 0 ? "Не найдено." : string.Join(", ", monarchies));

            Console.WriteLine("\n--- ЗАПРОС 2 (is): Количество республик с населением выше заданного ---");
            int minPopulation = ConsoleView.ReadIntNumber("Введите минимальное население:", 0, 1_000_000_000);
            Console.WriteLine($"Количество: {QueryProcessor.CountRepublicsWithPopulationAbove(arr, minPopulation)}");

            Console.WriteLine("\n--- ЗАПРОС 3 (as): Королевства с площадью меньше заданной ---");
            double maxArea = ConsoleView.ReadDoubleNumber("Введите максимальную площадь:", 0, 1_000_000_000);
            var kingdoms = QueryProcessor.FindKingdomsByArea(arr, maxArea);
            Console.WriteLine(kingdoms.Count == 0 ? "Не найдено." : string.Join(", ", kingdoms));

            Console.WriteLine("\n--- ЗАПРОС 4 (typeof): Количество объектов каждого типа ---");
            QueryProcessor.CountByType(arr);
        }

        private static void SortByPopulation(StateArray states)
        {
            Console.WriteLine("\n--- СОРТИРОВКА ПО НАСЕЛЕНИЮ (IComparable) ---");
            var arr = states.ToArray();
            Array.Sort(arr);

            foreach (var state in arr)
                state.Show();
        }

        private static void SortByNameDemo(StateArray states)
        {
            Console.WriteLine("\n--- СОРТИРОВКА ПО НАЗВАНИЮ (IComparer) ---");
            var arr = states.ToArray();
            Array.Sort(arr, new SortByName());

            foreach (var state in arr)
                state.Show();
        }

        private static void CloneDemo(StateArray states)
        {
            Console.WriteLine("\n--- КЛОНИРОВАНИЕ (ICloneable) ---");
            var original = states[0];
            var clone = (State)original.Clone();

            Console.WriteLine("Оригинал:");
            original.Show();

            Console.WriteLine("Клон:");
            clone.Show();

            Console.WriteLine($"Equals: {original.Equals(clone)}");
            Console.WriteLine($"ReferenceEquals: {ReferenceEquals(original, clone)}");
        }

        // Демонстрация виртуальных и невиртуальных методов
        private static void VirtualNonVirtualDemo(StateArray states)
        {
            Console.WriteLine("\n--- ВИРТУАЛЬНЫЕ vs НЕВИРТУАЛЬНЫЕ МЕТОДЫ ---");
            Console.WriteLine("Вызов через ссылку базового типа State:\n");

            foreach (var state in states.ToArray())
            {
                Console.WriteLine($"Фактический тип: {state.GetType().Name}");
                state.ShowNonVirtualDemo(); // Всегда State (невиртуальный)
                state.ShowVirtualDemo();    // По фактическому типу (виртуальный)
                Console.WriteLine();
            }

            Console.WriteLine("Пояснение: ShowNonVirtualDemo() вызывается по типу ссылки (State) —");
            Console.WriteLine("компилятор выбирает метод статически. ShowVirtualDemo() —");
            Console.WriteLine("по фактическому типу объекта — среда выполнения выбирает метод динамически.");
        }
    }
}