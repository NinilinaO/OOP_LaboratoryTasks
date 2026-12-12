using Lab10.Domain;
using System;
using System.Xml.Linq;

namespace Lab10.Domain
{
    public class Monarchy : State
    {
        private string monarchName;
        private string monarchyType;

        public string MonarchName
        {
            get => monarchName;
            set => monarchName = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value;
        }

        public string MonarchyType
        {
            get => monarchyType;
            set => monarchyType = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value;
        }

        public Monarchy() : base()
        {
            MonarchName = "Неизвестно";
            MonarchyType = "Неизвестно";
        }

        public Monarchy(string name, string continent, int population, double area,
                        string monarchName, string monarchyType)
            : base(name, continent, population, area)
        {
            MonarchName = monarchName;
            MonarchyType = monarchyType;
        }

        public Monarchy(Monarchy other) : base(other)
        {
            MonarchName = other.MonarchName;
            MonarchyType = other.MonarchyType;
        }

        public override void Show()
        {
            Console.WriteLine($"Монархия: {Name}, континент: {Continent}, население: {Population}, площадь: {Area:F2}, монарх: {MonarchName}, тип: {MonarchyType}");
        }

        public override void Init()
        {
            Console.WriteLine("Введите название монархии:");
            Name = Console.ReadLine();

            Console.WriteLine("Введите континент:");
            Continent = Console.ReadLine();

            Console.WriteLine("Введите население:");
            Population = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите площадь:");
            Area = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите имя монарха:");
            MonarchName = Console.ReadLine();

            Console.WriteLine("Введите тип монархии:");
            MonarchyType = Console.ReadLine();
        }

        public override void RandomInit()
        {
            Name = $"Монархия_{Random.Next(1, 100)}";
            Continent = "Европа";
            Population = Random.Next(1_000_000, 50_000_000);
            Area = Random.Next(10_000, 500_000);
            MonarchName = $"Монарх_{Random.Next(1, 100)}";
            MonarchyType = Random.Next(2) == 0 ? "Абсолютная" : "Конституционная";
        }

        public override void ShowVirtualDemo()
        {
            Console.WriteLine("[Virtual   ] Я метод класса Monarchy");
        }

        public new void ShowNonVirtualDemo()
        {
            Console.WriteLine("[NonVirtual] Я метод класса Monarchy");
        }

        public override bool Equals(object obj)
        {
            if (obj is not Monarchy other) return false;

            return base.Equals(obj)
                && MonarchName == other.MonarchName
                && MonarchyType == other.MonarchyType;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), MonarchName, MonarchyType);
        }

        public override object Clone()
        {
            return new Monarchy(this);
        }
    }
}