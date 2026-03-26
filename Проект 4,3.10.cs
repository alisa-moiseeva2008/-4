using System;
internal class Program
{
    static void Main(string[] args)
    {
        double distance = 10;    
        Console.WriteLine("а) Пробег по дням:");
        for (int day = 2; day <= 10; day++)
        {
            distance *= 1.1; 
            Console.WriteLine($"День {day}: {distance:F2} км");
        }
        distance = 10;
        double total = distance;    
        for (int day = 2; day <= 7; day++)
        {
            distance *= 1.1;
            total += distance;
        }    
        Console.WriteLine($"\nб) Суммарный путь за первые 7 дней: {total:F2} км");      
        Console.ReadKey();
    }
}