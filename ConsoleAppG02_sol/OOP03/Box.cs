using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{

    //genric class

    internal class Box<T>
    {
        public T Value { get; set; }
        public Box(T value)
        {
            Value = value;
        }

        public void PrintValue()
        {
            Console.WriteLine($"Value :{Value}");
        }

        public static void PrintGenericType(T obj)
        {

            Console.WriteLine($"Type :{obj.GetType()}");
        }
    }
}
