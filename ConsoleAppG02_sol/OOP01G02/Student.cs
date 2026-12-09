using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02
{
    internal class Student:Person
    {
       
        public string Major { get; set; } = default;

        public Student(int id) : base(id)
        {

        }
        public Student(int id, string name) : base(id, name)
        {

        }


    }
}
