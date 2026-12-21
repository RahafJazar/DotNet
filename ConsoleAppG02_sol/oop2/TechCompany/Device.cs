using System;
using System.Collections.Generic;
using System.Text;

namespace oop2.TechCompany
{
    internal abstract class Device
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public abstract string GetChargerType(); 
       
        public virtual string GetInfo()
        {
            return $"ID :{Id} , Name : {Name} , Price :{Price}";
        }
    }
}
