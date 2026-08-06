using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackExample.Stack
{
    public class Stackk
    {
        public int MaxSize { get; set; }
        public int[] ArrayStack { get; set; }
        public int Top { get; set; }

        public Stackk(int size)
        {
            this.MaxSize = size;
            this.ArrayStack = new int[MaxSize];
            this.Top = -1;
        }

        public void Push(int item)
        {
            Top++;
            ArrayStack[Top] = item;
        }

        public int Pop()
        {
            int OldTop = Top;
            Top--;
            return ArrayStack[OldTop];
        }

        public int Peak()
        {
            return ArrayStack[Top];
        }

        public bool isEmpty()
        {
            return Top == 0;
        }

        public bool isFull()
        {
            return Top == MaxSize - 1;
        }

        public void DisplayStack()
        {
            for(int i=Top; i >= 0; i--)
            {
                Console.WriteLine(ArrayStack[i]);
            }
        }
    }
}
