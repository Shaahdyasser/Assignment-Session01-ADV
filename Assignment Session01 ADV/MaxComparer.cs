using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class MaxComparer<T> where T : IComparable<T>
    {
        public T Max(T a, T b) => a.CompareTo(b) >= 0 ? a : b;
    }
}
