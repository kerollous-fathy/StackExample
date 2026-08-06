using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackExample.Stack
{
    public class StackNode
    {
        public int data { get; set; }
        public StackNode? Last { get; set; }

        public void DisplayStackNode()
        {
            Console.WriteLine(this.data);
        }
    }
}
