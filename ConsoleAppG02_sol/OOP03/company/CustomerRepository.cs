using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03.company
{
    internal class CustomerRepository : GenericRepository<Customer>
    {
        public List<Customer> Items { get; set; }=new List<Customer>();

        public void Add(Customer item)
        {
            Items.Add(item);
        }

        public void Delete(int id)
        {
            Items.Remove(Get(id));
        }

        public Customer Get(int id)
        {
            return Items.Find(x => x.Id == id);
        }

        public List<Customer> GetAll()
        {
            return Items;
        }
    }
}
