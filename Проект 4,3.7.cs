using System;
internal class Program
{
    static void Main(string[] args)
    {
        int sum = 0;     
        Console.WriteLine("Введите оценки по 10 предметам:");   
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Оценка {i}: ");
            int grade = int.Parse(Console.ReadLine());
            sum += grade;
        }  
        double average = (double)sum / 10;
        Console.WriteLine($"Средняя оценка: {average:F2}");     
        Console.ReadKey();
    }
}