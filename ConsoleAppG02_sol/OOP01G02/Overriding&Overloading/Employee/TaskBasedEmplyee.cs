using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02.Overriding_Overloading.Employee
{
    internal class TaskBasedEmplyee :PartTimeEmployee
    {
        public int[] Tasks { get; set; }

        public TaskBasedEmplyee (int[] tasks , int id , string name ,int hourRate  ):base(id,name ,tasks.Sum() ,hourRate)
        {
            Tasks = tasks;
        }

        public override decimal CalcSalary()
        {
            return Tasks.Sum() * HoursRate;
        }

        public override void show(object obj)
        {
            Console.WriteLine("derived-object");
        }
        public   void show(string str)
        {
            Console.WriteLine("derived-string");
        }
        public   new void sendMsg()
        {
            Console.WriteLine("Messgae from TaskBased Employe");
        }
    }
}
