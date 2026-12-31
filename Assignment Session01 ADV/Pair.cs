using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class Pair<TKey, TValue>
    {
        public TValue Value { get; }
        public TKey Key { get; }
        public Pair(TKey key, TValue value) { Key = key;  Value = value; }
        public override string ToString() => $"{Key} : {Value}";
    }
}
