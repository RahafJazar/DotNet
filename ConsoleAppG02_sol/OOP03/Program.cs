using System.Runtime.InteropServices;

namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Person p1 = new Person(4,"aya" ,new Address("Amman" , "Jordan "));
            //Console.WriteLine(p1.ToString());

            //Person p2 = p1.DeepCopy();
            //Console.WriteLine(p2.ToString());
            //p1.Name = "Samah";
            //p1.Id = 6;
            //p1.Address.Country = "Almania";
            //Console.WriteLine("AFter ");
            //Console.WriteLine(p1.ToString());
            //Console.WriteLine(p2.ToString());
            #region Generics Intro
            double x = 7.856, y = 8.646;
            Person p1 = new Person(3, "dsd", new Address("amman", "Jordan"));
            Person p2 = new Person(4, "dfdf", new Address("amman", "Jordan"));
            Console.WriteLine($"x: {p1} , y :{p2}");
            //Swap<Person>(ref p1, ref p2);
            //Console.WriteLine("After swap");

            //Console.WriteLine($"x: {p1} , y :{p2}");
            #endregion

            //List<int> numbers = new List<int>() { 3, 5, 25 };
            //numbers.Add(7);
            //List <Person> persons=new List<Person>() { p1, p2 };


            ////generic class
            //Box<int> box = new Box<int>(7);
            //box.PrintValue();
            //Box<string>.PrintGenericType("sdsd");

            ////stack
            // Console.WriteLine("Stack");
            //MyStack<int> stack = new MyStack<int>(6);
            //Console.WriteLine(stack.Peak());
            //stack.Push(5);
            //stack.Push(4);
            //Console.WriteLine(stack.Peak());


            #region Generic Methods
            List<Person> personList = new List<Person>() { p1, p2 ,new Person(1, "dsd", new Address("amman", "Jordan")) , new Person(2, "dsd", new Address("amman", "Jordan")) };
            Console.WriteLine("personList");
            personList.Sort();
            foreach(Person p in personList)
            {
                Console.WriteLine(p);
            }
            #endregion


            Pair<string, int> studentMark = new Pair<string, int>("amr", 87);
            Console.WriteLine(studentMark);
        }


        public static void Swap<T>(ref T x ,  ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }
       
      
       
    }
}
