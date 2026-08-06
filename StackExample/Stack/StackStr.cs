using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackExample.Stack
{
    public class StackStr
    {
        public int MaxSize { get; set; }
        public string[] ArrayStack { get; set; }
        public int Top { get; set; }

        public StackStr(int size)
        {
            this.MaxSize = size;
            this.ArrayStack = new string[MaxSize];
            this.Top = -1;
        }

        public void Push(string item)
        {
            if (!isFull())
            {
                Top++;
                ArrayStack[Top] = item;
            }
            else
                Console.WriteLine("Your Stack is Full");
        }

        public string Pop()
        {
            if (!isEmpty())
            {
                int OldTop = Top;
                Top--;
                return ArrayStack[OldTop];
            }
            else
            {
                Console.WriteLine("Your Stack is Empty");
                return ArrayStack[Top];
            }
        }

        public string Peak()
        {
            return ArrayStack[Top];
        }

        private bool isEmpty()
        {
            return Top == 0;
        }

        private bool isFull()
        {
            return Top == MaxSize - 1;
        }

        public void DisplayStack()
        {
            for (int i = Top; i >= 0; i--)
            {
                Console.WriteLine(ArrayStack[i]);
            }
        }
    }
}
