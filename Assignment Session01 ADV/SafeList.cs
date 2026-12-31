using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class SafeList<T>
    {
        private readonly List<T> _items = new();
        public int Count => _items.Count;
        public void Add(T item) => _items.Add(item);
        public T? Get(int index) =>
            index >= 0 && index < _items.Count ? _items[index] : default;
    }
}
