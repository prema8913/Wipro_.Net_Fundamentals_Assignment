using System;

public class PlaceCheck
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the first number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter the second number (single digit): ");
        int digit = Convert.ToInt32(Console.ReadLine());

        int temp = num;
        int place = 1; // 1=units, 2=tens, 3=hundreds, 4=thousands...

        bool found = false;

        while (temp > 0)
        {
            int currentDigit = temp % 10; // extract last digit
            if (currentDigit == digit)
            {
                switch (place)
                {
                    case 1: Console.WriteLine($"{digit} is in Units place of {num}"); break;
                    case 2: Console.WriteLine($"{digit} is in Tens place of {num}"); break;
                    case 3: Console.WriteLine($"{digit} is in Hundreds place of {num}"); break;
                    case 4: Console.WriteLine($"{digit} is in Thousands place of {num}"); break;
                    default: Console.WriteLine($"{digit} is in {place}th place of {num}"); break;
                }
                found = true;
                break;
            }
            temp /= 10;
            place++;
        }

        if (!found)
        {
            Console.WriteLine($"{digit} is not present in {num}");
        }
    }
}
