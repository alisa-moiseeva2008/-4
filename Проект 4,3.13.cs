using System;
internal class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        for (int n = 1; n <= 10; n++)
        {
            int square = 0;
            for (int i = 1; i <= 2 * n - 1; i += 2)
            {
                square += i;
            }
            sum += square;
            Console.WriteLine($"{n}^2 = {square}");
        } 
        Console.WriteLine($"\nСумма квадратов от 1 до 10 = {sum}");    
        Console.ReadKey();
    }
}