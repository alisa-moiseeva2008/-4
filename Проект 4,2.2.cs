using System;
internal class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        int count = 0;
        int num;  
        Console.WriteLine("Введите числа (0 для завершения):");
        do
        {
            Console.Write("Число: ");
            num = int.Parse(Console.ReadLine());
            if (num != 0)
            {
                sum += num;
                count++;
            }
        }
        while (num != 0);
        if (count > 0)
        {
            double average = (double)sum / count;
            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine($"Количество: {count}");
            Console.WriteLine($"Среднее арифметическое: {average:F2}");
        }
        Console.ReadKey();
    }
}