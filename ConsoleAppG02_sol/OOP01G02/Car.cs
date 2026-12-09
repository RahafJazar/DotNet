using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02
{
    internal class Car
    {
        public  string  Model{ get; set; }
        public double  Price { get; private set; }

      public Car(string model)
        {

            Model =  model;
          

        }

        public void setPrice(double price)
        {
            Price = price;
        }
    }
}
