using oop2.TechCompany.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop2.TechCompany
{
    internal  class Laptop:Device,ICamerable,IChtable
    {
        public string LargeScreeen { get; set; }
        public int Pixels { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override string GetChargerType()
        {
            return $"Lenovo charger";
        }

        public override string GetInfo()
        {
            return base.GetInfo() +"Largee screen : " + LargeScreeen;
        }

        public string RecordAVideo()
        {
          return  "Laptop Recording video"; 
        }

        public string TakeAPhoto()
        {
            return "Laptop taking a photo ";
        }

        string ICamerable.CheckPerson()
        {
            return "Laptop Check person From Camera";
        }
       
        string IChtable.CheckPerson()
        {
            return "Laptop Check person From Chat";
        }
       

    }
}
