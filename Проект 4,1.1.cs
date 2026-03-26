using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите целое число N: ");
        int N = int.Parse(Console.ReadLine());    
        int temp = N;
        Console.Write($"Цифры числа {N}: ");
        
        while (temp > 0)
        {
            int digit = temp % 10;
            Console.Write(digit + " ");
            temp /= 10;
        } 
        Console.ReadKey();
    }
}