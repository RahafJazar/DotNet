using System;
using System.Collections.Generic;
using System.Text;

namespace oop2
{
    internal class Money
    {

        private decimal moneyAmount;

        public decimal MoneyAmount
        {
            get { return moneyAmount; }
            set { moneyAmount = value; }
        }
        public string Currency { get; set; }

        public Money(decimal calue , string currency)
        {

            MoneyAmount = calue;
            Currency = currency;

        }


        //operator overloading 

        public static Money operator + (Money l, Money r)
        {
            return (l.Currency == r.Currency) ? new Money(l.MoneyAmount + r.MoneyAmount, l.Currency) : throw new InvalidOperationException();
        }

        public static bool operator == (Money l ,Money r)
        {
            return (l.Currency == r.Currency )&& (l.MoneyAmount ==r.MoneyAmount);
        }
        public static bool operator != (Money l ,Money r)
        {
            return !(l.Currency == r.Currency && l.MoneyAmount == r.MoneyAmount) ;
        }
    }
}
