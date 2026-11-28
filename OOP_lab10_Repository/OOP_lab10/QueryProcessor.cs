using Lab10.Domain;
using System;
using System.Collections.Generic;

namespace Lab10.ConsoleApp
{
    public static class QueryProcessor
    {
        // Запрос 1 (is): монархии на заданном континенте
        public static List<string> FindMonarchiesByContinent(State[] states, string continent)
        {
            var result = new List<string>();

            foreach (var state in states)
            {
                if (state is Monarchy && state.Continent.Equals(continent, StringComparison.OrdinalIgnoreCase))
                    result.Add(state.Name);
            }

            return result;
        }

        // Запрос 2 (is): количество республик с населением выше заданного
        public static int CountRepublicsWithPopulationAbove(State[] states, int minPopulation)
        {
            int count = 0;

            foreach (var state in states)
            {
                if (state is Republic && state.Population > minPopulation)
                    count++;
            }

            return count;
        }

        // Запрос 3 (as): королевства с площадью меньше заданной
        public static List<string> FindKingdomsByArea(State[] states, double maxArea)
        {
            var result = new List<string>();

            foreach (var state in states)
            {
                var kingdom = state as Kingdom;

                if (kingdom != null && kingdom.Area < maxArea)
                    result.Add(kingdom.Name);
            }

            return result;
        }

        // Запрос 4 (typeof): количество объектов каждого типа
        public static void CountByType(State[] states)
        {
            int republics = 0;
            int monarchies = 0;
            int kingdoms = 0;

            foreach (var state in states)
            {
                if (state.GetType() == typeof(Republic)) republics++;
                else if (state.GetType() == typeof(Monarchy)) monarchies++;
                else if (state.GetType() == typeof(Kingdom)) kingdoms++;
            }

            Console.WriteLine($"Республики: {republics}, Монархии: {monarchies}, Королевства: {kingdoms}");
        }
    }
}