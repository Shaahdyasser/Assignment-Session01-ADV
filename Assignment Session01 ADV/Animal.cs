using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    internal class Animal
    {
        public string Name { get; set; } = "Animal";
        public virtual string sound() => "";
    }
}
