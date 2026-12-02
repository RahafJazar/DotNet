using ConsoleApp06G02.Enums;
using   MathLibrary;
namespace ConsoleApp06G02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathHelper mathHelper = new MathHelper();
            Console.WriteLine(mathHelper.Sum(5, 20));
            #region Enums
            Gender gender;
            bool b = int.TryParse(Console.ReadLine(), out int number);
            gender = Enum.IsDefined<Gender>((Gender)number)?(Gender)number:0;

            Console.WriteLine(gender);
            #endregion

        }
    }
}
