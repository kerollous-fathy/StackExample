using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackExample.Stack;

namespace StackExample.Stack
{
    public class StackLinkedList
    {
        public StackNode? Top { get; set; }

        public void DisplayStackLinkedList()
        {
            Console.WriteLine("The Stack Basid in Linked List..........");
            StackNode current = Top;
            while (current != null)
            {
                current.DisplayStackNode();
                current = current.Last;
            }
        }

        public void Push(int item)
        {
            StackNode newNode = new StackNode();
            newNode.data = item;
            newNode.Last = Top;
            Top = newNode;
        }

        public StackNode Pop()
        {
            StackNode temp = Top;
            Top = Top.Last;
            return temp;
        }
    }
}
