using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.Overriding_Overloading.Employee
{
    internal class PartTimeEmployee : Employee
    {
        public decimal HoursRate { get; set; }  
        public int HoursNumber { get; set; }

        public PartTimeEmployee(int id, string name, int hoursNumber, decimal hoursRate ) : base(id, name)
        {
            HoursNumber = hoursNumber;
            HoursRate = hoursRate;
        }

        public string GetInfo()
        {
            return $"{base.GetInfo()} ,  Total Salary  :{ CalcSalary() }";
        }

        public override decimal CalcSalary()
        {
            return  HoursRate *HoursNumber;
        }
 
        public override void sendMsg()
        {
            Console.WriteLine("Messgae from PartTime Employe");
        }
    }
}
