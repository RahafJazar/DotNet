using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace OOP01G02
{
    internal struct Coin
    {
       public string currency;
        public int value;

        public Coin(string currency , int value )
        {
            Console.WriteLine("constructor with only value and currency  ");
            this.value = value;
            this.currency = currency;
        }
        public Coin(  int value ):this(currency:"",value:value)
        {
            Console.WriteLine("constructor with only value ");
            //this.value = value;
            //this.currency = "";
        }
        public override string ToString()
        {
            return $"{value}{currency}";
        }
    }
}
