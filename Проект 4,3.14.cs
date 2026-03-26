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
            int sum = 0;
            int factorial = 1;     
            for (int k = 1; k <= n; k++)
            {
                factorial *= k;
                sum += factorial;
                Console.WriteLine($"{k}! = {factorial}");
            }    
            Console.WriteLine($"\nСумма 1! + 2! + ... + {n}! = {sum}");
        }
        Console.ReadKey();
    }
}