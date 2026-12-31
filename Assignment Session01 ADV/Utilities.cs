using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class Utilities
    { 
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("Array is empty");

            T max = items[0];
            foreach (T item in items)
                if (item.CompareTo(max) > 0) max = item;
            return max;
        }
    }
}
