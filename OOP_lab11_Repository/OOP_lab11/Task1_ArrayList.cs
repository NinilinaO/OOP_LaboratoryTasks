using System;
using System.Collections;
using Lab10.Domain;

namespace OOP_lab11
{
    public static class Task1_ArrayList
    {
        public static void Run()
        {
            ArrayList list = new ArrayList();
            Random rnd = new Random();
            bool back = false;

            for (int i = 0; i < 5; i++)
                list.Add(ConsoleView.CreateRandomState(rnd));

            while (!back)
            {
                Console.WriteLine("\n--- ЗАДАНИЕ 11.1: ArrayList ---");
                Console.WriteLine("1. Показать все элементы коллекции (foreach)");
                Console.WriteLine("2. Добавить элемент (вручную или ДСЧ)");
                Console.WriteLine("3. Удалить элемент по индексу");
                Console.WriteLine("4. Выполнить 3 запроса (количество монархий, печать республик, суммарное население королевств)");
                Console.WriteLine("5. Клонировать коллекцию (Clone)");
                Console.WriteLine("6. Отсортировать коллекцию (Sort) и найти элемент");
                Console.WriteLine("7. Назад в главное меню");

                int choice = ConsoleView.ReadIntNumber("Выберите пункт (1-7):", 1, 8);

                switch (choice)
                {
                    case 1:
                        PrintCollection(list);
                        break;

                    case 2:
                        int mode = ConsoleView.ReadIntNumber("Способ добавления (1 - ДСЧ, 2 - Вручную):", 1, 3);
                        State newItem = mode == 1 ? ConsoleView.CreateRandomState(rnd) : ConsoleView.CreateStateManually();
                        list.Add(newItem);
                        Console.WriteLine("Элемент успешно добавлен в ArrayList.");
                        break;

                    case 3:
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Коллекция пуста, удалять нечего.");
                            break;
                        }
                        PrintCollection(list);
                        int idx = ConsoleView.ReadIntNumber($"Введите номер элемента для удаления (1 - {list.Count}):", 1, list.Count + 1);
                        list.RemoveAt(idx - 1);
                        Console.WriteLine("Элемент удален.");
                        break;

                    case 4:
                        ExecuteQueries(list);
                        break;

                    case 5:
                        ArrayList clonedList = (ArrayList)list.Clone();
                        for (int i = 0; i < clonedList.Count; i++)
                        {
                            if (clonedList[i] is ICloneable cloneable)
                                clonedList[i] = cloneable.Clone();
                        }
                        Console.WriteLine($"Клонирование выполнено. Элементов в копии: {clonedList.Count}");
                        PrintCollection(clonedList);
                        break;

                    case 6:
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Коллекция пуста.");
                            break;
                        }
                        list.Sort();
                        Console.WriteLine("Коллекция отсортирована (по названию / населению):");
                        PrintCollection(list);

                        Console.WriteLine("\nПоиск элемента в коллекции:");
                        State target = ConsoleView.CreateStateManually();
                        int foundIndex = list.IndexOf(target);
                        if (foundIndex >= 0)
                            Console.WriteLine($"Элемент найден на позиции {foundIndex + 1}!");
                        else
                            Console.WriteLine("Такой элемент в коллекции не найден.");
                        break;

                    case 7:
                        back = true;
                        break;
                }
            }
        }

        private static void PrintCollection(ArrayList list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Коллекция ArrayList пуста.");
                return;
            }
            int index = 1;
            foreach (object? obj in list)
            {
                Console.Write($"[{index++}] ");
                if (obj is State st) st.Show();
            }
        }

        private static void ExecuteQueries(ArrayList list)
        {
            // Запрос 1: is (количество монархий, включая королевства)
            int monarchyCount = 0;
            foreach (object? obj in list)
                if (obj is Monarchy) monarchyCount++;
            Console.WriteLine($"[Запрос 1] Количество монархий (включая королевства): {monarchyCount}");

            // Запрос 2: as (печать всех республик)
            Console.WriteLine("[Запрос 2] Список всех республик:");
            bool hasRepublics = false;
            foreach (object? obj in list)
            {
                Republic? rep = obj as Republic;
                if (rep != null)
                {
                    rep.Show();
                    hasRepublics = true;
                }
            }
            if (!hasRepublics) Console.WriteLine("  Республик не найдено.");

            // Запрос 3: typeof (суммарное население строго объектов типа Kingdom)
            long totalKingdomPop = 0;
            foreach (object? obj in list)
            {
                if (obj != null && obj.GetType() == typeof(Kingdom))
                {
                    totalKingdomPop += ((Kingdom)obj).Population;
                }
            }
            Console.WriteLine($"[Запрос 3] Суммарное население королевств (строго Kingdom): {totalKingdomPop}");
        }
    }
}
