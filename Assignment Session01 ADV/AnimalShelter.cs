using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class AnimalShelter<T> where T : Animal 
    {
        private readonly List<T> _animals = new();
        public void Add(T animal) => _animals.Add(animal);
        public void MakeSounds()
        {
            foreach (T a in _animals)
            Console.WriteLine(a.sound());
        }
    }
}