using System;

namespace PracticalWork9_Time
{
    public class TimeArray
    {
        private Time[] arr;

        // Конструктор без параметров
        public TimeArray()
        {
            arr = new Time[0];
        }

        // Конструктор с параметрами (заполнение ДСЧ)
        public TimeArray(int size)
        {
            arr = new Time[size];
            Random rnd = new Random();
            for (int i = 0; i < size; i++)
            {
                arr[i] = new Time(rnd.Next(0, 24), rnd.Next(0, 60));
            }
        }

        // Конструктор с заполнением из внешнего массива
        public TimeArray(Time[] externalArr)
        {
            arr = externalArr;
        }

        // Индексатор с проверкой выхода за пределы (выброс ArgumentException)
        public Time this[int index]
        {
            get
            {
                if (index < 0 || index >= arr.Length)
                {
                    throw new ArgumentException("Ошибка: Индекс находится за пределами массива!");
                }
                return arr[index];
            }
            set
            {
                if (index < 0 || index >= arr.Length)
                {
                    throw new ArgumentException("Ошибка: Индекс находится за пределами массива!");
                }
                arr[index] = value;
            }
        }

        public int Length => arr.Length;

        // Метод просмотра элементов массива
        public void Print()
        {
            if (arr == null || arr.Length == 0)
            {
                Console.WriteLine("Коллекция пуста.");
                return;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"[{i + 1}] - {arr[i]}   ");
            }
            Console.WriteLine();
        }
    }
}