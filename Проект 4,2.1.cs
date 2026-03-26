using System;
internal class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        int num;
        
        Console.WriteLine("Введите числа (0 для завершения):");    
        do
        {
            Console.Write("Число: ");
            num = int.Parse(Console.ReadLine());
            sum += num;
        }
        while (num != 0);   
        Console.WriteLine($"Сумма всех введенных чисел: {sum}");   
        Console.ReadKey();
    }
}