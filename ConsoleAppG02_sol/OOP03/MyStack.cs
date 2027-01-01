using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal class MyStack<T>
    {
        T[] items; //privat (encapsulation)
        int top; //private //num of items 
        
        public int Count => top;
        public MyStack(int capacity)
        {
            items = new T[capacity];
        }

        public void Push(T item)
        {
            if (top < items.Length)
            {
                items[top++] = item;
            }
        }
        public T Pop()
        {
            if (top > 0)
            {
                return items[--top];
            }
            else
            {
                throw new InvalidOperationException("Can't Pop as stack is  ready empty");
            }
        }

        public T Peak()
        {
            if(top > 0)
            {
                return items[top - 1];
            }
            else
            {
                return default;
            }
        }
    }
}
