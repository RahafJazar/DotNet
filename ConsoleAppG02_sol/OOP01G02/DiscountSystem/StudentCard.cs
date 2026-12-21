using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.DiscountSystem
{
    internal class StudentCard:BaseCard
    {
        private const decimal flatDiscount = 50; 
        public override decimal ApplyDiscount(decimal price)
        {

            return price >= 50 ? price - flatDiscount : 0;
    
        }
        public override string DiscountDetails()
        {
            return "Fixed  50EGP  discount";
        }
    }
}
