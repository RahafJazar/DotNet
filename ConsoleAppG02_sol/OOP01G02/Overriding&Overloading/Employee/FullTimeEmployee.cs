using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.Overriding_Overloading.Employee
{
    internal class FullTimeEmployee:Employee
    {
        public decimal Salary { get; set; } //استخدمنا decimal لانا بنحتاج  دقة عالية بالرواتب ولانه decimal =16byte
        public decimal Bonus { get; set; }
        public FullTimeEmployee(   int id , string name ,decimal salary, decimal bonus) :base(id,name) {
            Salary = salary;
            Bonus = bonus;
        }

        public string GetInfo()
        {
            return $"{base.GetInfo()} ,  Total Salary  :{Salary+Bonus}";
        }

        public override decimal CalcSalary()
        {
            return Salary + Bonus;
        }
    }
} 
