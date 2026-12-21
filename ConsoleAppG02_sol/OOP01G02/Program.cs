using OOP01G02.DiscountSystem;
using OOP01G02.Overriding_Overloading;
using OOP01G02.Overriding_Overloading.Employee;
using System.Xml.Linq;

namespace OOP01G02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region OOP Struct

            //Allocate Bytes for the coin variables in the stack 
            //(has int & string ) => 4 bytes for int & reference of string ( 4 bytes for string reference) 
            //set default values for the structr variables (int is  0 & string is null 

            /*  Coin c1 = new Coin(value:75, currency :"JOD")  ;
             Console.WriteLine(c1.ToString());
              Coin c2 = new Coin(5);
              c2 = c1;
              Console.WriteLine(c2.ToString());
              c1.value = 50;
              Console.WriteLine(c2.ToString()); //will not modify on c2 because it's value type , will not affect 
              Console.ReadLine();*/

            #endregion
            #region OOP Encapsulation

            //Allocate Bytes for the coin variables in the stack 
            //(has int & string ) => 4 bytes for int & reference of string ( 4 bytes for string reference) 
            //set default values for the structr variables (int is  0 & string is null 

            //BankAccount bk = new BankAccount(3, "Sarza") { Kafeel = "gg" };
            //Console.WriteLine(bk.ToString());
            //bk.Deposit(20);
            //Console.WriteLine(bk.ToString());
            //bk.Withdraw(100);
            //Console.WriteLine(bk.ToString());
            //bk.Id = 4;
            #endregion

            #region OOP 
            /*    Car jetour = new Car("Jetour");
                PhoneBook note = new PhoneBook(6); 
                bool isPersonAdded = note.TryAddPerson(4, "Ali", 456777);
                note.names[0] = "yara";
                for(int i=0; i < note.size; i++)
                {

                    Console.WriteLine(i +": " + note.names[i]);
                }

                bool b = note.TryEditNumber("Ali", 45678);

                Console.WriteLine(note.getPerson(4));
                Console.WriteLine( "\nPerson data:    ");

                for(int i=0; i < note.Size; i++)
                {
                    Console.WriteLine(note[i]);
                }*/


            #endregion


            #region Classes
            /* Student st;
             //allocate 4 bytes for an object reference in the stack /
             //this variable can carry a reference of  object type "Student" 

             st = new Student(3443434);
             Console.WriteLine(st.Greet());
             st = new Student(64543,"Sally");
             Console.WriteLine(st.Name);
             //1-allocate the required bytes in the heap 
             //2-initialize these bytes with their defaults 
             //3-call user defined constructor if exist 
             //4-set the reference in the variable in the stack */

            #endregion


            #region  Polymorhism
            /* //Overloading
             Calculator calc = new Calculator();
             calc.Add(0.00,  0.00);
             calc.show(3);
             calc.show(5.00f);
             calc.show('A');*/

            //Method Hiding
            Employee fullEmp = new FullTimeEmployee(5, "Ziad", 1000.30m, 400);
            Console.WriteLine(fullEmp.GetInfo());
            //overriding
            Employee emp = new FullTimeEmployee(45, "Layla", 543, 54);
            Play(emp);
            emp = new TaskBasedEmplyee([10, 29, 14], 5, "Dalia", 300);
            Play(emp);

            Employee pt = new TaskBasedEmplyee([4, 3, 4],45, "Farah", 50);
            pt.sendMsg();
            pt.show("hello");
            #endregion

            Console.ReadLine();

        }


        public static void Play(Employee em)
        {
            Console.WriteLine(em.GetInfo());
        }

        //الجوكر 
        public static decimal Checkout(BaseCard card, decimal price)
        {
            return card.ApplyDiscount(price);
        }
    }
}
