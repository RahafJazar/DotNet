using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary1
{
    internal class Child:Parent
    {
        public void BeforeInheritance()
        {
            Parent pt = new Parent();
            pt.PublicProp = 5;
            pt.InternalProp = 7;
            pt.ProtectedInternalProp = 6788;
        }
        public void AfterInheritance()
        {
             
           PublicProp = 5;
            InternalProp = 7;
            ProtectedInternalProp = 6788;
            ProtectedProp = 765;
            PrivateProtectedProp = 454;
            
        }
    }
}
