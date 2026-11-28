using Lab10.Domain;
using System.Collections;

namespace Lab10.ConsoleApp
{
    public class SortByName : IComparer
    {
        public int Compare(object ob1, object ob2)
        {
            if (ob1 is not State s1 || ob2 is not State s2)
                return 0;

            return string.Compare(s1.Name, s2.Name, System.StringComparison.Ordinal);
        }
    }
}