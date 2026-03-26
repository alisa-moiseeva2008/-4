using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("а) Числа от 20 до 35:");
        for (int i = 20; i <= 35; i++)
        {
            Console.WriteLine(i);
        }
        Console.Write("\nб) Введите b (b > 10): ");
        int b = int.Parse(Console.ReadLine());     
        for (int i = 10; i <= b; i++)
        {
            Console.WriteLine($"{i}^2 = {i * i}");
        }
        Console.Write("\nв) Введите a (a < 50): ");
        int a = int.Parse(Console.ReadLine());      
        for (int i = a; i <= 50; i++)
        {
            Console.WriteLine($"{i}^3 = {i * i * i}");
        }
        Console.Write("\nг) Введите a: ");
        a = int.Parse(Console.ReadLine());
        Console.Write("   Введите b (b < a): ");
        b = int.Parse(Console.ReadLine());      
        for (int i = a; i >= b; i--)
        {
            Console.WriteLine(i);
        }       
        Console.ReadKey();
    }
}