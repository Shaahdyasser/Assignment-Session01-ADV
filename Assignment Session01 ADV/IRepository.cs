using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session01_ADV
{
    public interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        bool Remove(int id);
    }
}
