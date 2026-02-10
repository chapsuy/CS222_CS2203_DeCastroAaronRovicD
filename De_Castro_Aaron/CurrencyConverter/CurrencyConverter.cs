using System;

public class HelloWorld
{
    public static void Main()
    {
        Console.WriteLine("Enter amount in USD: ");
        double USD=double.Parse(Console.ReadLine());
        Console.WriteLine("Enter exchange rate from USD to EUR: ");
        double EUR=double.Parse(Console.ReadLine());
        double value=USD*EUR;
        Console.WriteLine("Amount in EUR: {0:F2} ", value );
    }
}