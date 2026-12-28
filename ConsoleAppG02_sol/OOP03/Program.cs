namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Person p1 = new Person(4,"aya" ,new Address("Amman" , "Jordan "));
            Console.WriteLine(p1.ToString());

            Person p2 = p1.DeepCopy();
            Console.WriteLine(p2.ToString());
            p1.Name = "Samah";
            p1.Id = 6;
            p1.Address.Country = "Almania";
            Console.WriteLine("AFter ");
            Console.WriteLine(p1.ToString());
            Console.WriteLine(p2.ToString());
        }


    }
}
