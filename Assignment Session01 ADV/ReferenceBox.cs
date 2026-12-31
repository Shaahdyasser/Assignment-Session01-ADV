using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class ReferenceBox<T> where T : class
    {
        public T? Value { get; set; }
        public bool HasValue => Value != null;
    }
}
