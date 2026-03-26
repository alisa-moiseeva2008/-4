using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите количество этапов N: ");
        int N = int.Parse(Console.ReadLine());  
        double position = 1; 
        double totalPath = 0;
        int direction = -1; 
        for (int i = 1; i <= N; i++)
        {
            double step = 1.0 / i;
            totalPath += step;
            position += direction * step;
            direction = -direction; 
        }      
        Console.WriteLine($"а) Расстояние от дома после {N} этапов: {Math.Abs(position):F4} км");
        Console.WriteLine($"б) Общий пройденный путь: {totalPath:F4} км");
        
        Console.ReadKey();
    }
}