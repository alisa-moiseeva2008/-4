using System;
internal class Program
{
    static void Main(string[] args)
    {
        int num;   
        do
        {
            Console.Write("Введите число от 1 до 100: ");
            num = int.Parse(Console.ReadLine());
            
            if (num < 1 || num > 100)
                Console.WriteLine("Ошибка! Число вне диапазона. Повторите ввод.");
        }
        while (num < 1 || num > 100);
        Console.WriteLine($"Вы ввели корректное число: {num}");     
        Console.ReadKey();
    }
}