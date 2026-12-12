using System;
using Lab10.Domain;

namespace Lab10.Domain
{
    public abstract class State : IComparable, ICloneable
    {
        private static readonly Random Rnd = new Random();

        private string name;
        private string continent;
        private int population;
        private double area;

        protected static Random Random => Rnd;

        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value) ? "Без названия" : value;
        }

        public string Continent
        {
            get => continent;
            set => continent = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value;
        }

        public int Population
        {
            get => population;
            set => population = value < 0 ? 0 : value;
        }

        public double Area
        {
            get => area;
            set => area = value < 0 ? 0 : value;
        }

        protected State()
        {
            Name = "Без названия";
            Continent = "Неизвестно";
            Population = 0;
            Area = 0;
        }

        protected State(string name, string continent, int population, double area)
        {
            Name = name;
            Continent = continent;
            Population = population;
            Area = area;
        }

        protected State(State other)
        {
            Name = other.Name;
            Continent = other.Continent;
            Population = other.Population;
            Area = other.Area;
        }

        public abstract void Show();
        public abstract void Init();
        public abstract void RandomInit();

        // Виртуальный метод — вызовется по фактическому типу объекта
        public virtual void ShowVirtualDemo()
        {
            Console.WriteLine("[Virtual   ] Я метод класса State");
        }

        // Невиртуальный метод — всегда вызовется по типу ссылки
        public void ShowNonVirtualDemo()
        {
            Console.WriteLine("[NonVirtual] Я метод класса State");
        }

        public override bool Equals(object obj)
        {
            if (obj is not State other) return false;

            return Name == other.Name
                && Continent == other.Continent
                && Population == other.Population
                && Math.Abs(Area - other.Area) < 1e-9;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Continent, Population, Area);
        }

        public override string ToString()
        {
            return $"{Name} ({Continent}), население: {Population}, площадь: {Area:F2}";
        }

        public int CompareTo(object obj)
        {
            if (obj is not State other) throw new ArgumentException("Объект не является State", nameof(obj));
            int nameCmp = string.Compare(Name, other.Name, StringComparison.Ordinal);
            if (nameCmp != 0) return nameCmp;
            return Population.CompareTo(other.Population);
        }



        public abstract object Clone();
    }
}