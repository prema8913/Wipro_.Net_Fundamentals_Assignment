using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Increment_strings
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the string");
            String str = Console.ReadLine();
            char[] x=new char[str.Length];
            int i=0;
           foreach(char c in str)
           {
               x[i]=(char)(c+1);
               i++;
           }
           for(int j=0;j<str.Length;j++)
           {
               Console.Write(x[j]);
           }
           
        }
    }
}
