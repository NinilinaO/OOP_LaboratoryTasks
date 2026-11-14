using System;
using System.Text;

namespace PracticalWork9_Time
{
    public class Program
    {
        // Индивидуальное задание для Части 3 (Вариант 12): Нахождение минимального значения
        public static Time FindMinValue(TimeArray timeArray)
        {
            if (timeArray.Length == 0) return null;

            Time minTime = timeArray[0];
            int minMinutes = minTime.Hours * 60 + minTime.Minutes;

            for (int i = 1; i < timeArray.Length; i++)
            {
                int currentMinutes = timeArray[i].Hours * 60 + timeArray[i].Minutes;
                if (currentMinutes < minMinutes)
                {
                    minMinutes = currentMinutes;
                    minTime = timeArray[i];
                }
            }
            return minTime;
        }

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            bool exit = false;
            Time t1 = new Time(3, 15);
            Time t2 = new Time(3, 15);
            TimeArray timeCollection = null;

            while (!exit)
            {
                ConsoleView.ShowMenu();
                int choice = ConsoleView.ReadIntNumber("Выберите пункт меню (1-6):", 1, 7);

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- ЧАСТЬ 1: РАБОТА С КЛАССЕМОМ TIME ---");
                        int h = ConsoleView.ReadIntNumber("Введите часы (0-23):", 0, 24);
                        int m = ConsoleView.ReadIntNumber("Введите минуты (0-59):", 0, 60);
                        t1 = new Time(h, m);
                        Console.WriteLine($"Создан объект t1: {t1}");

                        int subM = ConsoleView.ReadIntNumber("Введите количество минут для вычитания:", 0, 500);
                        Time tResult = t1.SubtractMinutesMethod(subM);
                        Console.WriteLine($"Результат вычитания {subM} минут: {tResult}");
                        break;

                    case 2:
                        Console.WriteLine("\n--- ЧАСТЬ 2: ПЕРЕГРУЗКА ОПЕРАЦИЙ ---");
                        Console.WriteLine($"Текущий объект t1: {t1}");

                        t1 = --t1;
                        Console.WriteLine($"После применения декремента (--t1): {t1}");

                        Time tZeroed = !t1;
                        Console.WriteLine($"После применения оператора '!' (обнуление): {tZeroed}");

                        int hoursVal = t1;
                        Console.WriteLine($"Неявное приведение к int (часы): {hoursVal}");

                        bool hasTime = (bool)t1;
                        Console.WriteLine($"Явное приведение t1 к bool (не пустое?): {hasTime}");

                        Console.WriteLine($"t1 == t2 : {t1 == t2}");
                        Console.WriteLine($"t1 != t2 : {t1 != t2}");
                        break;

                    case 3:
                        Console.WriteLine("\n--- ЧАСТЬ 3: КОЛЛЕКЦИЯ TIME_ARRAY (ПОИСК МИНИМУМА) ---");
                        int size = ConsoleView.ReadIntNumber("Введите размер коллекции (от 1 до 20):", 1, 21);

                        Console.WriteLine("Выберите способ заполнения: 1 - Случайные числа (ДСЧ), 2 - Вручную");
                        int fillMethod = ConsoleView.ReadIntNumber("", 1, 3);

                        if (fillMethod == 1)
                        {
                            timeCollection = new TimeArray(size);
                        }
                        else
                        {
                            Time[] manualArr = new Time[size];
                            for (int i = 0; i < size; i++)
                            {
                                Console.WriteLine($"Элемент {i + 1}:");
                                int mh = ConsoleView.ReadIntNumber("Часы:", 0, 24);
                                int mm = ConsoleView.ReadIntNumber("Минуты:", 0, 60);
                                manualArr[i] = new Time(mh, mm);
                            }
                            timeCollection = new TimeArray(manualArr);
                        }

                        Console.WriteLine("\nСформированная коллекция времени:");
                        timeCollection.Print();

                        Time minTimeObj = FindMinValue(timeCollection);
                        Console.WriteLine($"\n> Минимальное значение времени в коллекции (Вариант 12): {minTimeObj}");
                        break;

                    case 4:
                        Console.WriteLine("\n--- ПРОВЕРКА ИСКЛЮЧЕНИЙ ИНДЕКСАТОРА ---");
                        if (timeCollection == null || timeCollection.Length == 0)
                        {
                            Console.WriteLine("Сначала создайте коллекцию в пункте 3!");
                            break;
                        }
                        timeCollection.Print();
                        int badIndex = ConsoleView.ReadIntNumber("Введите заведомо неверный индекс (например, -1 или 100):", -50, 500);
                        try
                        {
                            Time tItem = timeCollection[badIndex];
                            Console.WriteLine($"Элемент: {tItem}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Успешно перехвачено исключение: {ex.Message}");
                        }
                        break;

                    case 5:
                        Console.WriteLine($"\nВсего создано объектов класса Time в программе: {Time.GetObjectCount()}");
                        break;

                    case 6:
                        exit = true;
                        Console.WriteLine("Завершение работы программы. Нажмите любую клавишу для выхода...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}