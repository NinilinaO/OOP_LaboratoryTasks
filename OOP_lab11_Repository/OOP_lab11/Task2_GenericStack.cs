using System;
using System.Collections.Generic;
using Lab10.Domain;

namespace OOP_lab11
{
    public static class Task2_GenericStack
    {
        public static void Run()
        {
            Stack<State> stack = new Stack<State>();
            Random rnd = new Random();
            bool back = false;

            for (int i = 0; i < 5; i++)
                stack.Push(ConsoleView.CreateRandomState(rnd));

            while (!back)
            {
                Console.WriteLine("\n--- ЗАДАНИЕ 11.2: Stack<State> (LIFO) ---");
                Console.WriteLine("1. Просмотреть стек (foreach)");
                Console.WriteLine("2. Добавить элемент в вершину стека (Push)");
                Console.WriteLine("3. Извлечь элемент из вершины стека (Pop)");
                Console.WriteLine("4. Выполнить 3 запроса");
                Console.WriteLine("5. Клонировать стек");
                Console.WriteLine("6. Отсортировать стек и найти элемент");
                Console.WriteLine("7. Назад в главное меню");

                int choice = ConsoleView.ReadIntNumber("Выберите пункт (1-7):", 1, 8);

                switch (choice)
                {
                    case 1:
                        PrintStack(stack);
                        break;

                    case 2:
                        int mode = ConsoleView.ReadIntNumber("Способ добавления (1 - ДСЧ, 2 - Вручную):", 1, 3);
                        State item = mode == 1 ? ConsoleView.CreateRandomState(rnd) : ConsoleView.CreateStateManually();
                        stack.Push(item);
                        Console.WriteLine("Элемент помещен на вершину стека.");
                        break;

                    case 3:
                        if (stack.Count == 0)
                        {
                            Console.WriteLine("Стек пуст, извлекать нечего.");
                            break;
                        }
                        State popped = stack.Pop();
                        Console.Write("Извлечен элемент с вершины: ");
                        popped.Show();
                        break;

                    case 4:
                        ExecuteQueries(stack);
                        break;

                    case 5:
                        State[] tempArr = stack.ToArray();
                        Stack<State> clonedStack = new Stack<State>();
                        for (int i = tempArr.Length - 1; i >= 0; i--)
                        {
                            clonedStack.Push((State)tempArr[i].Clone());
                        }
                        Console.WriteLine($"Клонирование стека завершено. Элементов: {clonedStack.Count}");
                        PrintStack(clonedStack);
                        break;

                    case 6:
                        if (stack.Count == 0)
                        {
                            Console.WriteLine("Стек пуст.");
                            break;
                        }
                        State[] arrToSort = stack.ToArray();
                        Array.Sort(arrToSort);
                        stack.Clear();
                        for (int i = arrToSort.Length - 1; i >= 0; i--)
                        {
                            stack.Push(arrToSort[i]);
                        }
                        Console.WriteLine("Стек отсортирован:");
                        PrintStack(stack);

                        Console.WriteLine("\nВведите данные элемента для поиска в стеке:");
                        State target = ConsoleView.CreateStateManually();
                        bool exists = stack.Contains(target);
                        Console.WriteLine(exists ? "Элемент найден в стеке!" : "Элемент отсутствует в стеке.");
                        break;

                    case 7:
                        back = true;
                        break;
                }
            }
        }

        private static void PrintStack(Stack<State> stack)
        {
            if (stack.Count == 0)
            {
                Console.WriteLine("Стек пуст.");
                return;
            }
            int pos = 1;
            foreach (State st in stack)
            {
                Console.Write($"[{pos++}] ");
                st.Show();
            }
        }

        private static void ExecuteQueries(Stack<State> stack)
        {
            int kingdomCount = 0;
            foreach (State st in stack)
                if (st is Kingdom) kingdomCount++;
            Console.WriteLine($"[Запрос 1] Количество королевств в стеке: {kingdomCount}");

            Console.WriteLine("[Запрос 2] Все монархии в стеке:");
            bool found = false;
            foreach (State st in stack)
            {
                if (st is Monarchy mon)
                {
                    mon.Show();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("  Монархий не найдено.");

            int maxRepPop = -1;
            string maxRepName = "";
            foreach (State st in stack)
            {
                if (st is Republic rep && rep.Population > maxRepPop)
                {
                    maxRepPop = rep.Population;
                    maxRepName = rep.Name;
                }
            }
            if (maxRepPop >= 0)
                Console.WriteLine($"[Запрос 3] Самая населенная республика: {maxRepName} ({maxRepPop} чел.)");
            else
                Console.WriteLine("[Запрос 3] Республик в стеке нет.");
        }
    }
}
