using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01G02
{
    internal struct PhoneBook
    {
        public int size;
        public string[] names;
        public int[] numbers;


        public int Size { get => size; init; }

        public PhoneBook(int size)
        {
            this.size = size;
            names = new string[size];
            numbers = new int[size];
        }

        public bool TryAddPerson(int position , string name , int number)
        {
            //validate on the position 
            if(position <0 || position >= size || string.IsNullOrWhiteSpace(name) )
            {
                //throw new ArgumentException("Wrong data entered");
                return false;
            }

            names[position] = name;
            numbers[position] = number;
            return true;
        }

        public string getPerson(int position)
        {
            if(position <0 || position >= size)
            {
                return "Person Not Found, Invalid Index";
            }
            return $"Name :{names[position]} , Number : {numbers[position]}";
        }

        public string this[int position]
        {
            get
            {
                if (position < 0 || position >= size)
                {
                    return "Person Not Found, Invalid Index";
                }
                return $"Name :{names[position]} , Number : {numbers[position]}";
            }
        }

        public bool TryEditNumber(string? name , int newNum)
        {
            for(int i=0; i<size; i++)
            {
                if ( !string.IsNullOrWhiteSpace(name)  && !string.IsNullOrWhiteSpace(names[i]))
                {
                    if(names[i].Equals(name))
                    {
                        numbers[i] = newNum;
                        return true;
                    }
                   
                }
            }
            return false;
        }
    }
}
