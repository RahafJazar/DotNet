using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.DiscountSystem
{
    internal class BaseCard
    {
        public string OwnerName { get; init; }
        private decimal disountRate;

        public decimal DiscountRate
        {
            get { return disountRate; }
            protected set
            {
                disountRate = value;
            }
        }

        //return Price after Discount 

        public virtual decimal ApplyDiscount(decimal price) {
            return price -(price* disountRate);
        }

        public virtual string DiscountDetails()
        {
            return  $"Basic Percentage discount "  ;
        }

 
       
    }
}
