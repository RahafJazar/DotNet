using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02
{
    internal class Person
    {
        public int Id { get; set; } = default;
        public string Name { get; set; } = default; 
        public int age;
        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                age = (value <= 0 || value >= 100) ? throw new ArgumentException("Invalid age value") : value;
            }
        }

        //pparameterless constructor =>مكتوب explicitly
        public Person():base()
        {
           
        }
        public Person(int id)
        {
            Console.WriteLine("New Person Created by Constructor with 1 parameter");
            this.Id = id;
        }
        public Person(int id, string name) : this(id)
        {
            Console.WriteLine("New Person Created  by Constructor with 2 parameter");

            this.Name = name;
        }

        public string Greet()
        {
            return $"Hi I'm {Name}";
        }
    }
}
