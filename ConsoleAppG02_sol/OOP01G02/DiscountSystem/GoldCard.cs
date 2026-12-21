using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.DiscountSystem
{
    internal class GoldCard:BaseCard
    {
        public GoldCard(){
            DiscountRate = 0.20m;
        }
        public override string DiscountDetails()
        {
            return  "Fixed 20% discount" ;
        }
    }
}
