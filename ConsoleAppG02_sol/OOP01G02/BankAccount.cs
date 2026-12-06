using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Text;

namespace OOP01G02
{
    internal struct BankAccount
    {
        private int id; //field 
        public int Id { get { return id; } set { id = value > 0 ? value : throw new ArgumentException("Id can't be negative"); } } //property
        public string Name;
        private decimal Balance;

        public BankAccount(int id , string name)
        {
            Id = id;
            Name = name;
            Deposit(Balance);
        }
        public override string ToString()
        {
            return $"ID: {Id} , Name : {Name} , Balance :{Balance}";
        }

        public bool Deposit(decimal amount)
           
        {
            if (amount <= 0)
            {
                return false;
            }
            Balance += amount;
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if(Balance < amount || amount <= 0|| amount >10000)
            {
                return false;
            }
            Balance -= amount;
            return true;
        }
        public decimal getBalance()
        {
            return Balance;
        }
        
    }
}
