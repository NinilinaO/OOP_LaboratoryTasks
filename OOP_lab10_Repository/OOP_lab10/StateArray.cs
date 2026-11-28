using Lab10.Domain;
using System;

namespace Lab10.ConsoleApp
{
    public class StateArray
    {
        private State[] arr;

        public StateArray()
        {
            arr = Array.Empty<State>();
        }

        public StateArray(int size)
        {
            if (size < 0)
                throw new ArgumentException("Размер не может быть отрицательным.", nameof(size));

            arr = new State[size];
        }

        public StateArray(State[] externalArr)
        {
            if (externalArr is null)
                throw new ArgumentNullException(nameof(externalArr));

            arr = (State[])externalArr.Clone();
        }

        public int Length => arr.Length;

        public State this[int index]
        {
            get
            {
                if (index < 0 || index >= arr.Length)
                    throw new ArgumentException("Индекс находится за пределами массива!");

                return arr[index];
            }
            set
            {
                if (index < 0 || index >= arr.Length)
                    throw new ArgumentException("Индекс находится за пределами массива!");

                arr[index] = value;
            }
        }

        public State[] ToArray() => (State[])arr.Clone();

        public void Print()
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Коллекция пуста.");
                return;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"[{i + 1}] ");

                if (arr[i] is null)
                    Console.WriteLine("(пусто)");
                else
                    arr[i].Show();
            }
        }
    }
}