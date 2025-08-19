using System;

public class ArrayOperations
{
    public static void Main(string[] args)
    {
        int[] arr = new int[10];

        Console.WriteLine("Enter 10 integers:");

        // Input
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Element {0}: ", i + 1);
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Sort in descending order
        Array.Sort(arr);
        Array.Reverse(arr);

        Console.WriteLine("\nElements in Descending Order:");
        foreach (int num in arr)
        {
            Console.Write(num + " ");
        }

        // Find min, max and sum
        int min = arr[0], max = arr[0], sum = 0;
        foreach (int num in arr)
        {
            if (num < min)
                min = num;
            if (num > max)
                max = num;
            sum += num;
        }

        Console.WriteLine("\n\nMinimum Value: " + min);
        Console.WriteLine("Maximum Value: " + max);
        Console.WriteLine("Sum of Elements: " + sum);
    }
}
