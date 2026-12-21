using oop2.TechCompany;
using oop2.TechCompany.Interfaces;

namespace oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Money m1 = new Money(20,"Egp");
            Money m2 = new Money(40,"Egp");

            Money m3 = m1 + m2;
            Console.WriteLine(m1 == m2);


            ICamerable cmb = new Laptop();
            Device dvv = new Laptop();
            Laptop lp = new Laptop();
            Laptop lpI = (Laptop)cmb;

            //lp= > بوصل ل(implement+inherit)
            //dvv => only in the Device
            //cmb= > only in icamerable things
            Takesnap(lpI);
            Takesnap(new SmartPhone());



            ICamerable camera2 = new SmartPhone();
            IChtable chat2 = new SmartPhone();
            Console.WriteLine(camera2.CheckPerson());
            Console.WriteLine(chat2.CheckPerson());

        }

        public static void Takesnap(ICamerable camerable)
        {
           Console.WriteLine(  camerable.TakeAPhoto());
        }
    }
}
