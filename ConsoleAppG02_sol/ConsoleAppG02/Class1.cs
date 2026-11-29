using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppG02  
{
    internal class Student
    {
        public int? Id { get; set; }
        public Course? course  = null;
    }  
    internal class Course
    {
        public int? Id { get; set; }
        
    }
}
