using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class SimpleStack<T>
    {
        private List<T> Stack { get; set; } = new List<T>();

        public void Push(T item)
        {
            Stack.Add(item);
        }

        public T Pop()
        {
            if (Count() > 0)
            {
                T item = Stack[Count() - 1];
                Stack.Remove(item);
                return item;
            }
            else throw new NotSupportedException();
        }

        public T Peek()
        {
            return Stack[Count() - 1];
        } 

        public int Count()
        {
            int count = 0;
            foreach (T item in Stack)
            {
                count++;
            }
            return count;
        }
    }
}
