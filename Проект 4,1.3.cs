using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите целое число в десятичной системе: ");
        int N = int.Parse(Console.ReadLine());    
        int original = N;
        string binary = "";   
        while (N > 0)
        {
            binary = (N % 2) + binary;
            N /= 2;
        }
        Console.WriteLine($"{original} в десятичной СС = {binary} в двоичной СС");
        Console.ReadKey();
    }
}