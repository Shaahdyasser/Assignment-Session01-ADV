using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class Factory<T> where T : new()
    {
        public T Create() => new T();
    }
}
