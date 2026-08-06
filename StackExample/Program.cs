using StackExample.Stack;
namespace StackExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stackk stack = new Stackk(5);
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            stack.Push(4);
            stack.Push(5);

            stack.Pop();

            stack.DisplayStack();
        }
    }
}
