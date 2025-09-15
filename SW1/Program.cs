using System;

class Program
{
    // Method to check if a number is prime
    static bool IsPrime(int num)
    {
        if (num <= 1) return false;
        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0)
                return false;
        }
        return true;
    }

    static (double peso, double yen) ConvertCurrency(double dollar)
    {
        double pesoRate = 57.17;    
        double yenRate = 146.67;    

        double peso = dollar * pesoRate;
        double yen = dollar * yenRate;

        return (peso, yen);
    }

    static void Main()
    {
        string input = "10 23 35 49 7";
        string[] numbers = input.Split(' ');

        Console.WriteLine("Enter string: " + input);
        for (int i = 0; i < numbers.Length; i++)
        {
            int num = int.Parse(numbers[i]);
            if (IsPrime(num))
                Console.WriteLine($"{i + 1}. {num} \t Prime");
            else
                Console.WriteLine($"{i + 1}. {num} \t Composite");
        }

        double[] dollars = { 59, 200, 500 };

        Console.WriteLine("\nDollar($)\tPhil Peso(P)\tJpn Yen(Y)");
        foreach (double d in dollars)
        {
            var (peso, yen) = ConvertCurrency(d);
            Console.WriteLine($"{d}\t\t{peso:F2}\t\t{yen:F2}");
        }
    }
}