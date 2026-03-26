using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите число в семеричной системе: ");
        string base7 = Console.ReadLine();
        int decimalNum = 0;
        int power = 1; 
        for (int i = base7.Length - 1; i >= 0; i--)
        {
            int digit = int.Parse(base7[i].ToString());
            decimalNum += digit * power;
            power *= 7;
        } 
        Console.WriteLine($"{base7} в семеричной СС = {decimalNum} в десятичной СС");
        Console.ReadKey();
    }
}