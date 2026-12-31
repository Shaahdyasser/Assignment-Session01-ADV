using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class Product : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
