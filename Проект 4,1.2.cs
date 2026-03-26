using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите начальную сумму вклада (руб): ");
        double N = double.Parse(Console.ReadLine());     
        double target = 100000;
        double current = N;
        int months = 0;
        while (current < target)
        {
            current += current * 0.02; // +2% каждый месяц
            months++;
            Console.WriteLine($"Месяц {months}: {current:F2} руб");
        }
        Console.WriteLine($"\nДля накопления {target} руб потребуется {months} месяцев");   
        Console.ReadKey();
    }
}