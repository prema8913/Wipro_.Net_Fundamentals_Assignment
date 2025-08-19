// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class operators
{
    public static void Main(string[] args)
    {
        Console.WriteLine ("ENter two numbers");
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        b=++a;
        Console.WriteLine("By pre increment The values of a is {0} and b is {1}",a,b);
        b=a++;
        Console.WriteLine("By pre increment The values of a is {0} and b is {1}",a,b);
        Console.WriteLine("Swap two numbers");
        int temp=a;
        a=b;
        b=temp;
         Console.WriteLine("After swapping The values of a is {0} and b is {1}",a,b);

    }
}