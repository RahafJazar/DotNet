using System;
using System.Collections.Generic;
using System.Text;

namespace MathLibrary
{
    public class MathHelper
    {

        //sugar syntax -> arrow 
        public int Sum(int x, int y) => x += y;
         
        public int Subtract(int x, int y)
        {
            return x - y;

        }
    }
}
