
using App.Classes;
using System.Linq.Expressions;

internal class Program
{
    static void Main()
    {
        SimpleStack<int> intStack = new SimpleStack<int>();

        try { Console.WriteLine(intStack.Pop()); }
        catch { Console.WriteLine("Empty stack"); }

        intStack.Push(1);
        intStack.Push(2);
        intStack.Push(3);
        intStack.Push(4);
        intStack.Push(5);
        intStack.Push(6);

        Console.WriteLine(intStack.Pop());
        Console.WriteLine(intStack.Peek());
        Console.WriteLine(intStack.Pop());
        intStack.Push(42);
        Console.WriteLine(intStack.Peek());
        Console.WriteLine(intStack.Pop());
        }
}