using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class Container <T>
    {
        private readonly List<T> list = new List<T>();
        public void Add(T item) => list.Add(item);
        public T Get (int index) => list[index];
    }
}
