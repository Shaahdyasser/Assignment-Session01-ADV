using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class ValueBox<T> where T : struct
    {
        public T Value { get; set; }
    }
}
