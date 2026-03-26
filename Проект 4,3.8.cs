using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество предметов: ");
        int count = int.Parse(Console.ReadLine());      
        double sum = 0;
        for (int i = 1; i <= count; i++)
        {
            Console.Write($"Введите массу предмета {i}: ");
            double weight = double.Parse(Console.ReadLine());
            sum += weight;
        } 
        double average = sum / count;
        Console.WriteLine($"Средняя масса: {average:F2}");  
        Console.ReadKey();
    }
}