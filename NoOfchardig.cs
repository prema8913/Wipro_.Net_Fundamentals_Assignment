// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class NoOfchardig
{
    public static void Main(string[] args)
    {
        Console.WriteLine ("Enter string");
        String s=Console.ReadLine();
        int digcnt=0,chcnt=0;
        foreach(char c in s)
        {
            if(Char.IsDigit(c))
            {
                digcnt++;
            }
            else if(Char.IsLetter(c))
            {
                chcnt++;
            }
        }
        Console.WriteLine("number of chcnt and digcnt are {0},{1}",chcnt,digcnt);
    }
}