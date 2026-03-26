using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите целое число в десятичной системе: ");
        int N = int.Parse(Console.ReadLine()); 
        int original = N;
        string base5 = "";
        while (N > 0)
        {
            base5 = (N % 5) + base5;
            N /= 5;
        }
        Console.WriteLine($"{original} в десятичной СС = {base5} в пятеричной СС");  
        Console.ReadKey();
    }
}