using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите число в двоичной системе: ");
        string binary = Console.ReadLine();  
        int decimalNum = 0;
        int power = 1; 
        
        for (int i = binary.Length - 1; i >= 0; i--)
        {
            if (binary[i] == '1')
                decimalNum += power;
            power *= 2;
        }
        Console.WriteLine($"{binary} в двоичной СС = {decimalNum} в десятичной СС"); 
        Console.ReadKey();
    }
}