using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02
{
    internal class Employeee:Person
    {

     
        public decimal Salary { get; set; } = default;
    

        public Employeee(int id):base(id)
        {
         
        }
        public Employeee(int id, string name) :base(id,name)
        {
             
        }


        


    }
 
}
