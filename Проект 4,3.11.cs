using System;
internal class Program
{
    static void Main(string[] args)
    {
        double area = 100; 
        double yield = 20;  
        Console.WriteLine("а) Урожайность по годам:");
        for (int year = 2; year <= 8; year++)
        {
            area *= 1.05; 
            yield *= 1.02; 
            Console.WriteLine($"Год {year}: {yield:F2} ц/га");
        }
        area = 100;
        yield = 20;
        Console.WriteLine("\nб) Площадь участка:");
        for (int year = 2; year <= 7; year++)
        {
            area *= 1.05;
            if (year >= 4)
                Console.WriteLine($"Год {year}: {area:F2} га");
        }
        area = 100;
        yield = 20;
        double totalHarvest = 0;   
        for (int year = 1; year <= 6; year++)
        {
            totalHarvest += area * yield;
            area *= 1.05;
            yield *= 1.02;
        }
        Console.WriteLine($"\nв) Урожай за первые 6 лет: {totalHarvest:F2} центнеров");
        Console.ReadKey();
    }
}