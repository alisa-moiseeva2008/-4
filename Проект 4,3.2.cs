using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите число M: ");
        int M = int.Parse(Console.ReadLine());   
        Console.Write("Введите количество повторений N: ");
        int N = int.Parse(Console.ReadLine());      
        for (int i = 0; i < N; i++)
        {
            Console.Write(M + " ");
        }      
        Console.ReadKey();
    }
}