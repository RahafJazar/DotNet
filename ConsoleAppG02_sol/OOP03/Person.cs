using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class Person
    {
        public Person(int id, string name, Address address)
        {
            Id = id;
            Name = name;
            Address = address;
        }

        public int Id { get; set; }
        public string Name { get; set; } = default;
        public Address Address { get; set; } = default;



        public override string ToString()
        {
            return $"ID:  {Id} ,Name : {Name} ,Address : {Address.ToString()}";
        }
        public Person ShallowCopy()
        {
            return new Person(Id, Name, Address);
        }
        public Person DeepCopy()
        {
            return new Person(Id, Name, new Address(Address.Country, Address.City));
        }

    }
}
