using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.Overriding_Overloading
{
    internal class Calculator
    {

        //new ; implement Polymorphism Concept => any addition you want to overload Add Method , not need to recall 
        public double Add(double x, double y)
        {
            return x + y;
        }
        public float Add(float x, float y)
        {
            return x + y;
        }
        public void print(string x, string y)
        {
            Console.WriteLine(x+ y);
        }
        public void print( int[] x, int[] y)
        {
            Console.WriteLine(x[0]);
        }
        public void show( int  x)
        {
            Console.WriteLine("int");
        }
        public void show( double  x)
        {
            Console.WriteLine("double");
        }
        public void show( object  x)
        {
            Console.WriteLine("object");
        }

        //old :not implement  overload concept. => so if you want to add doubles num . you  need to create an AddDouble and int the calling change tot AddDouble
        public int AddInt(int x, int y)
        {
            return x + y;
        }
        public float AddFloat(float x, float y)
        {
            return x + y;
        }



    }
}