// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class Login
{
    public static void Main(string[] args)
    {
        Console.WriteLine ("Enter username and password");
        String s="ABC";
        String s1="PASS";
        int i=0;
        while(i<3)
        {
        String user=Console.ReadLine();
        String pass=Console.ReadLine();
            if(user==s&&pass==s1)
            {
                Console.WriteLine("Success");
            }
            i++;
        }
                    Console.WriteLine("Access Denied");

    }
}