using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.Overriding_Overloading.Employee
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Employee(int id ,string name)
        {
            Id = id;
            Name = name;
        }
      

        public string GetInfo()
        {
            return $"ID :{Id} ,Name : {Name}";
        }
        public virtual   decimal  CalcSalary()
        {
            return  0;
        }

        public virtual void sendMsg()
        {
            Console.WriteLine("Messgae from Employe");
        }

        public virtual void show(object obj)
        {
            Console.WriteLine("Show-object");
        }
    }
}
