using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary1;
namespace OOP01G02
{
    internal class Child2:Parent
    {
        public void BeforeInheritance()
        {
            Parent pt = new Parent();
            pt.PublicProp = 5;
         
        }


        public void AfterInheritance()
        {

            PublicProp = 5;
            ProtectedInternalProp = 6788;
            ProtectedProp = 765;

        }
    }
}
