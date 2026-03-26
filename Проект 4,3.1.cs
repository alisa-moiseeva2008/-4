using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите длину ряда N: ");
        int N = int.Parse(Console.ReadLine());      
        for (int i = 0; i < N; i++)
        {
            Console.Write("20 ");
        }
        Console.ReadKey();
    }
}