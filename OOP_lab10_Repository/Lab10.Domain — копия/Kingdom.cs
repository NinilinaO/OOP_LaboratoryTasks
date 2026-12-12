using Lab10.Domain;
using System;
using System.Xml.Linq;

namespace Lab10.Domain
{
    public class Kingdom : Monarchy
    {
        private int coronationYear;
        public Monarchy BaseMonarchy => new Monarchy(Name, Continent, Population, Area, MonarchName, MonarchyType);

        public int CoronationYear
        {
            get => coronationYear;
            set => coronationYear = value < 0 ? 0 : value;
        }

        public Kingdom() : base()
        {
            CoronationYear = 0;
        }

        public Kingdom(string name, string continent, int population, double area,
                       string monarchName, string monarchyType, int coronationYear)
            : base(name, continent, population, area, monarchName, monarchyType)
        {
            CoronationYear = coronationYear;
        }

        public Kingdom(Kingdom other) : base(other)
        {
            CoronationYear = other.CoronationYear;
        }

        public override void Show()
        {
            Console.WriteLine($"Королевство: {Name}, континент: {Continent}, население: {Population}, площадь: {Area:F2}, монарх: {MonarchName}, тип: {MonarchyType}, год коронации: {CoronationYear}");
        }

        public override void Init()
        {
            base.Init();

            Console.WriteLine("Введите год коронации:");
            CoronationYear = Convert.ToInt32(Console.ReadLine());
        }

        public override void RandomInit()
        {
            base.RandomInit();
            CoronationYear = Random.Next(1000, 2025);
        }

        public override void ShowVirtualDemo()
        {
            Console.WriteLine("[Virtual   ] Я метод класса Kingdom");
        }

        public new void ShowNonVirtualDemo()
        {
            Console.WriteLine("[NonVirtual] Я метод класса Kingdom");
        }

        public override bool Equals(object obj)
        {
            if (obj is not Kingdom other) return false;

            return base.Equals(obj) && CoronationYear == other.CoronationYear;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), CoronationYear);
        }

        public override object Clone()
        {
            return new Kingdom(this);
        }
    }
}