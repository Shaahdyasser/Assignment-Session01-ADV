using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Assignment_Session01_ADV
{
    public class Repository<T> : IRepository<T> where T : class,IEntity, new()
    {
        private readonly List<T> items = new();
        public void Add(T item) => items.Add(item);
        public T? GetById(int id) => items.Find(x => x.Id == id);
        public IEnumerable<T> GetAll() => items;
        public bool Remove(int id) => items.RemoveAll(x => x.Id == id) > 0;
        public T CreateEmpty() => new T();
    }
}
