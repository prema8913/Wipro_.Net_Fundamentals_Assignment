// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;
using System.Linq;

public class String_Manipulation
{
    public static void Main(string[] args)
    {
        Console.WriteLine ("Enter the string");
        String s=Console.ReadLine();
        for(int i=s.Length-1;i>=0;i--)
        {
        Console.Write(s[i]);            
        }
        Console.WriteLine ();
        //string rev=new string(s.Reverse().ToArray());
        //Console.WriteLine(rev);
        Console.WriteLine(s.Substring(1));
       char[] arr = s.ToCharArray();
        for (int i = 0; i < arr.Length; i++)
        {
            if (char.IsLetter(arr[i]))
            {
                arr[i] = '$'; 
            }
        }

        string modified = new string(arr);
        Console.WriteLine("Original string is {0} and Modified is {1}",s,modified);
    }
}