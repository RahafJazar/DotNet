using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace oop2.TechCompany.Interfaces
{
    internal interface IChtable
    {

        public string Chat()
        {
            return "Chatting  ";
        }

        public string CheckPerson();
    }
}
