using oop2.TechCompany.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace oop2.TechCompany
{
    internal class SmartPhone:Phone,ICamerable,IChtable
    {

        public int Pixels { get; set; }
        public string  TouchScreen { get; set; }

        public string TakeAPhoto()
        {
            return "Smartphone taking photo";
        }

        public string RecordAVideo()
        {
            return "Smartphone record video";
        }

        public string Chat()
        {
            return "Smartphone chat  via sms & whatsapp";
        }


        string ICamerable.CheckPerson()
        {
            return "Smartphone Check person From Camera";
        }
        string IChtable.CheckPerson()
        {
            return "Smartphone Check person From Chat";
        }
        
    }
}
