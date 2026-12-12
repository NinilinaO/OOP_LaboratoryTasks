using Lab10.Domain;
using System;
using System.Xml.Linq;

namespace Lab10.Domain
{
    public class Republic : State
    {
        private string presidentName;

        public string PresidentName
        {
            get => presidentName;
            set => presidentName = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value;
        }

        public Republic() : base()
        {
            PresidentName = "Неизвестно";
        }

        public Republic(string name, string continent, int population, double area, string presidentName)
            : base(name, continent, population, area)
        {
            PresidentName = presidentName;
        }

        public Republic(Republic other) : base(other)
        {
            PresidentName = other.PresidentName;
        }

        public override void Show()
        {
            Console.WriteLine($"Республика: {Name}, континент: {Continent}, население: {Population}, площадь: {Area:F2}, президент: {PresidentName}");
        }

        public override void Init()
        {
            Console.WriteLine("Введите название республики:");
            Name = Console.ReadLine();

            Console.WriteLine("Введите континент:");
            Continent = Console.ReadLine();

            Console.WriteLine("Введите население:");
            Population = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите площадь:");
            Area = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите имя президента:");
            PresidentName = Console.ReadLine();
        }

        public override void RandomInit()
        {
            Name = $"Республика_{Random.Next(1, 100)}";
            Continent = "Евразия";
            Population = Random.Next(1_000_000, 100_000_000);
            Area = Random.Next(10_000, 1_000_000);
            PresidentName = $"Президент_{Random.Next(1, 100)}";
        }

        public override void ShowVirtualDemo()
        {
            Console.WriteLine("[Virtual   ] Я метод класса Republic");
        }

        public new void ShowNonVirtualDemo()
        {
            Console.WriteLine("[NonVirtual] Я метод класса Republic");
        }

        public override bool Equals(object obj)
        {
            if (obj is not Republic other) return false;

            return base.Equals(obj) && PresidentName == other.PresidentName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), PresidentName);
        }

        public override object Clone()
        {
            return new Republic(this);
        }
    }
}