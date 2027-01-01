using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03.company
{
    internal class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        public List<T> Items { get; set; }=new List<T>();

        public void Add(T item)
        { 
            Items.Add(item);

        }

        public void Delete(int id)
        {
            Items.Remove(Get(id));
        }

        public T Get(int id)
        {
            return Items.Find(x => x.Id == id);
        }

        public List<T> GetAll()
        {
            return Items;
        }
    }
}
