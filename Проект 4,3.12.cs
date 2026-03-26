using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите натуральное число n: ");
        int n = int.Parse(Console.ReadLine());
        int square = 0;
        Console.Write($"{n}^2 = ");
        
        for (int i = 1; i <= 2 * n - 1; i += 2)
        {
            square += i;
            Console.Write(i);
            if (i < 2 * n - 1)
                Console.Write(" + ");
        }
        Console.WriteLine($" = {square}"); 
        Console.ReadKey();
    }
}