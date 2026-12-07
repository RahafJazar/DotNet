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

            BankAccount bk = new BankAccount(3, "Sarza") { Kafeel = "gg" };
            Console.WriteLine(bk.ToString());
            bk.Deposit(20);
            Console.WriteLine(bk.ToString());
            bk.Withdraw(100);
            Console.WriteLine(bk.ToString());
            bk.Id = 4;
            #endregion

 

            Console.ReadLine();

        }
    }
}
