using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text;

namespace OOP03
{
    internal class Pair<T1,T2>
    {

        public Pair(T1 t1, T2 t2)
        {
            First = t1;
            Second = t2;
        }

        public T1 First { get; private set; }
        public T2? Second { get; private set; }


        public override string ToString()
        {

            return $"First :{First} ,Second :{Second}";
        }
    }
}
