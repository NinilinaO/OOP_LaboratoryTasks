using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lab10.Domain;

namespace OOP_lab11
{
    public class TestCollections
    {
        public LinkedList<Kingdom> Col1_Value { get; private set; }
        public LinkedList<string> Col1_String { get; private set; }
        public SortedDictionary<Monarchy, Kingdom> Col2_KeyValue { get; private set; }
        public SortedDictionary<string, Kingdom> Col2_StringValue { get; private set; }

        private Kingdom firstElem;
        private Kingdom middleElem;
        private Kingdom lastElem;
        private Kingdom notExistingElem;

        public TestCollections(int count)
        {
            Col1_Value = new LinkedList<Kingdom>();
            Col1_String = new LinkedList<string>();
            Col2_KeyValue = new SortedDictionary<Monarchy, Kingdom>();
            Col2_StringValue = new SortedDictionary<string, Kingdom>();

            firstElem = new Kingdom();
            middleElem = new Kingdom();
            lastElem = new Kingdom();

            for (int i = 0; i < count; i++)
            {
                Kingdom item = new Kingdom(
                    name: $"Королевство_{i:D4}",
                    continent: "Европа",
                    population: 1_000_000 + i * 1000,
                    area: 50_000 + i * 10,
                    monarchName: $"Монарх_{i}",
                    monarchyType: i % 2 == 0 ? "Конституционная" : "Абсолютная",
                    coronationYear: 1000 + (i % 1020)
                );

                Monarchy baseKey = item.BaseMonarchy;
                string strKey = item.ToString();

                Col1_Value.AddLast(item);
                Col1_String.AddLast(strKey);
                Col2_KeyValue.Add(baseKey, item);
                Col2_StringValue.Add(strKey, item);

                if (i == 0)
                    firstElem = (Kingdom)item.Clone();
                else if (i == count / 2)
                    middleElem = (Kingdom)item.Clone();
                else if (i == count - 1)
                    lastElem = (Kingdom)item.Clone();
            }

            notExistingElem = new Kingdom("Несуществующее_Королевство", "Антарктида", 10, 10, "Никто", "Нет", 2026);
        }

        public void AddElement(Kingdom item)
        {
            Monarchy key = item.BaseMonarchy;
            string strKey = item.ToString();

            if (!Col2_KeyValue.ContainsKey(key))
            {
                Col1_Value.AddLast(item);
                Col1_String.AddLast(strKey);
                Col2_KeyValue.Add(key, item);
                Col2_StringValue.Add(strKey, item);
                Console.WriteLine("Элемент успешно добавлен во все 4 коллекции.");
            }
            else
            {
                Console.WriteLine("Ошибка: элемент с таким ключом уже существует в SortedDictionary.");
            }
        }

        public void RemoveElement(Kingdom item)
        {
            Monarchy key = item.BaseMonarchy;
            string strKey = item.ToString();

            bool removed = Col1_Value.Remove(item);
            Col1_String.Remove(strKey);
            Col2_KeyValue.Remove(key);
            Col2_StringValue.Remove(strKey);

            Console.WriteLine(removed ? "Элемент удален из всех 4 коллекций." : "Элемент для удаления не найден.");
        }

        public void MeasureSearchTimes()
        {
            Console.WriteLine("\n================ ЗАМЕР ВРЕМЕНИ ПОИСКА (В ТИКАХ) ================");
            MeasureSingle("1. ПЕРВЫЙ элемент", firstElem);
            MeasureSingle("2. ЦЕНТРАЛЬНЫЙ элемент", middleElem);
            MeasureSingle("3. ПОСЛЕДНИЙ элемент", lastElem);
            MeasureSingle("4. ОТСУТСТВУЮЩИЙ элемент", notExistingElem);
        }

        private void MeasureSingle(string label, Kingdom target)
        {
            Console.WriteLine($"\n--- {label} ({target.Name}) ---");

            Monarchy targetKey = target.BaseMonarchy;
            string targetStr = target.ToString();
            Stopwatch sw = new Stopwatch();
            bool found;

            sw.Restart();
            found = Col1_Value.Contains(target);
            sw.Stop();
            Console.WriteLine($"LinkedList<Kingdom>.Contains             : {sw.ElapsedTicks,6} тиков | Найден: {found}");

            sw.Restart();
            found = Col1_String.Contains(targetStr);
            sw.Stop();
            Console.WriteLine($"LinkedList<string>.Contains              : {sw.ElapsedTicks,6} тиков | Найден: {found}");

            sw.Restart();
            found = Col2_KeyValue.ContainsKey(targetKey);
            sw.Stop();
            Console.WriteLine($"SortedDictionary<Monarchy,K>.ContainsKey : {sw.ElapsedTicks,6} тиков | Найден: {found}");

            sw.Restart();
            found = Col2_StringValue.ContainsKey(targetStr);
            sw.Stop();
            Console.WriteLine($"SortedDictionary<string,K>.ContainsKey   : {sw.ElapsedTicks,6} тиков | Найден: {found}");

            sw.Restart();
            found = Col2_KeyValue.ContainsValue(target);
            sw.Stop();
            Console.WriteLine($"SortedDictionary<Monarchy,K>.ContainsVal : {sw.ElapsedTicks,6} тиков | Найден: {found}");
        }
    }
}
