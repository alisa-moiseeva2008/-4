using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите предельное значение M: ");
        int M = int.Parse(Console.ReadLine());  
        int a = 0, b = 1;
        Console.WriteLine($"Числа Фибоначчи, не превышающие {M}:");
        Console.Write(a + " " + b + " ");
        int next = a + b;
        while (next <= M)
        {
            Console.Write(next + " ");
            a = b;
            b = next;
            next = a + b;
        } 
        Console.ReadKey();
    }
}