using System;

namespace PracticalWork9_Time
{
    public class Time
    {
        private int hours;
        private int minutes;

        // Статическая компонента для подсчета созданных объектов (п. 4 Части 1)
        private static int objectCount = 0;

        // Свойства с валидацией
        public int Hours
        {
            get => hours;
            set
            {
                if (value < 0) hours = 0;
                else hours = value;
            }
        }

        public int Minutes
        {
            get => minutes;
            set
            {
                if (value < 0)
                {
                    minutes = 0;
                }
                else if (value > 59)
                {
                    Hours += value / 60;
                    minutes = value % 60;
                }
                else
                {
                    minutes = value;
                }
            }
        }

        // Конструктор без параметров
        public Time()
        {
            Hours = 0;
            Minutes = 0;
            objectCount++;
        }

        // Конструктор с параметрами
        public Time(int hours, int minutes)
        {
            Hours = hours;
            Minutes = minutes;
            objectCount++;
        }

        // Статический метод для получения количества объектов
        public static int GetObjectCount() => objectCount;

        // Метод по варианту 12 (Часть 1): Вычитание минут (int) с проверкой границ
        public Time SubtractMinutesMethod(int m)
        {
            int totalMinutes = this.hours * 60 + this.minutes - m;
            if (totalMinutes < 0) totalMinutes = 0;
            return new Time(totalMinutes / 60, totalMinutes % 60);
        }

        // --- ЧАСТЬ 2: Перегрузка операций для класса Time (Вариант 12) ---

        // Унарное обнуление часов и минут (!)
        public static Time operator !(Time t)
        {
            return new Time(0, 0);
        }

        // Унарное вычитание минуты (--) с проверкой, чтобы не было меньше 0
        public static Time operator --(Time t)
        {
            int totalMinutes = t.hours * 60 + t.minutes - 1;
            if (totalMinutes < 0) totalMinutes = 0;
            return new Time(totalMinutes / 60, totalMinutes % 60);
        }

        // Операции приведения типа:
        // Неявное к int — количество часов
        public static implicit operator int(Time t)
        {
            return t.hours;
        }

        // Явное к bool — true, если часы и минуты не равны нулю
        public static explicit operator bool(Time t)
        {
            return t.hours != 0 || t.minutes != 0;
        }

        // Бинарные операции сравнения:
        public static bool operator ==(Time t1, Time t2)
        {
            if (ReferenceEquals(t1, t2)) return true;
            if (t1 is null || t2 is null) return false;
            return t1.hours == t2.hours && t1.minutes == t2.minutes;
        }

        public static bool operator !=(Time t1, Time t2)
        {
            return !(t1 == t2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Time t) return this == t;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(hours, minutes);
        }

        public override string ToString()
        {
            return $"{Hours:D2}:{Minutes:D2}";
        }
    }
}