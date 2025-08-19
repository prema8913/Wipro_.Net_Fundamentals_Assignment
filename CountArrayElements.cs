using System;

public class CountArrayElements
{
    public static void Main(string[] args)
    {
        int[] arr = {10, 20, 30, 40, 50};

        int count = 0;

        // Count manually
        foreach (int element in arr)
        {
            count++;
        }

        Console.WriteLine("Number of elements in the array: " + count);
    }
}
