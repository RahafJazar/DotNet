using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class Person:ICloneable,IComparable<Person>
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
      
        public Person DeepCopy()
        {
            return new Person(Id, Name, new Address(Address.Country, Address.City));
        }


        //Shallow copy OR Deep Copy
        public object Clone()
        {
            return (Person)MemberwiseClone();
        }

         //p1.ComapareTo(p2)
         //+ve -> caller is bigger
         //-ve ->  caller is smaller
         //0 -> there's equal
        public int CompareTo(Person? other)
        {
            return Id == other.Id ? 0 : Id > other.Id ? 1 : -1;
        }
    }
}
