using System;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите n (1 < n <= 10): ");
        int n = int.Parse(Console.ReadLine());
        
        if (n <= 1 || n > 10)
        {
            Console.WriteLine("Ошибка: n должно быть от 2 до 10");
        }
        else
        {
            double sum = 1; 
            int factorial = 1;
            
            Console.WriteLine("1/1! = 1");    
            for (int k = 2; k <= n; k++)
            {
                factorial *= k;
                double term = 1.0 / factorial;
                sum += term;
                Console.WriteLine($"1/{k}! = {term:F6}");
            }
            Console.WriteLine($"\nСумма 1 + 1/2! + ... + 1/{n}! = {sum:F6}");
        }
        
        Console.ReadKey();
    }
}