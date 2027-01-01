using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03.company
{
    internal interface IGenericRepository<T>
    {

        public List<T> Items { get; set; }

        public void Add(T item);

        public void Delete(int id);
        public T Get(int id);
        public List<T> GetAll();
    }
}
