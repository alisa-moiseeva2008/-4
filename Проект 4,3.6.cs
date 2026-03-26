using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите x: ");
        double x = double.Parse(Console.ReadLine());      
        double sum = 0;
        double term = x;      
        for (int i = 1; i <= 11; i += 2)
        {
            sum += term / i;
            term *= x * x; 
        }  
        Console.WriteLine($"Сумма = {sum:F4}");
        Console.ReadKey();
    }
}