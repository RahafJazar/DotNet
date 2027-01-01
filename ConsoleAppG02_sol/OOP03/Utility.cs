using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OOP03
{
    internal class Utility
    {
        public static T Max<T>(T item1, T item2) where T : IComparable<T>
        {

            int result = item1.CompareTo(item2);
            return result > 0 ? item1 : (result < 0 ? item2 : item1);
        }

        public static void PrintList<T>(List<T> val)
        {
            foreach (T item in val)
            {
                Console.WriteLine(item);

            }

        }
    }
}