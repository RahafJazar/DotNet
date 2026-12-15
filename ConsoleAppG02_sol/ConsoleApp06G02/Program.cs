using ConsoleApp06G02.Enums;
using   MathLibrary;
namespace ConsoleApp06G02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* MathHelper mathHelper = new MathHelper();
             Console.WriteLine(mathHelper.Sum(5, 20));
             #region Enums
             Gender gender;
             bool b = int.TryParse(Console.ReadLine(), out int number);
             gender = Enum.IsDefined<Gender>((Gender)number)?(Gender)number:0;

             Console.WriteLine(gender);
             Console.WriteLine("Please Enter student data");
             Student st1 = new Student();

             bool isvalid;
             bool isEmpty;
             bool isNotString;
             string name;
             do
             {
                 Console.WriteLine("Name : ");
                 name = Console.ReadLine() !;
                 isEmpty = string.IsNullOrEmpty(name) ;
                 isNotString = name.Any(char.IsLetter);
             }
             while (isEmpty || !isNotString);
             st1.Name = name;

             int age;
             do
             {
                 Console.WriteLine("Age : ");
                 isvalid = int.TryParse(Console.ReadLine(), out age);
             }
             while (!isvalid);
             st1.Age = age;
             Gender gender_text;
             do
             {
                 Console.WriteLine("Gender (male/female):  ");
                 isvalid = Enum.TryParse<Gender>(Console.ReadLine(),true, out  gender_text);
             }
             while (!isvalid);
             st1.Egender = gender_text;

             Console.Clear();
             Console.WriteLine("The data is  ");
             Console.WriteLine($"Name : {st1.Name} \n Age : {st1.Age} \n Gender : {st1.Egender} ");


             #endregion*/
            int[] original = { 1, 2, 3 };
            int[] copy = (int[])original.Clone();
            original[0] = 5;
            foreach(int  a in copy)
            {
                Console.Write(a + ",");
            }


        }
    }
}
