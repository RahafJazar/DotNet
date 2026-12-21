using System;
using System.Collections.Generic;
using System.Text;

namespace oop2.TechCompany.Interfaces
{
    internal interface ICamerable
    {

        public int Pixels { get; set; }

        public string TakeAPhoto();
        public string RecordAVideo();

        public string CheckPerson();

    }
}
