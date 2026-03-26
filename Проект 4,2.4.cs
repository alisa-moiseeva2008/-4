using System;
internal class Program
{
    static void Main(string[] args)
    {
        Random rnd = new Random();
        int num;
        int attempts = 0;       
        Console.WriteLine("Генерация случайных чисел до выпадения 7:");  
        do
        {
            num = rnd.Next(1, 11); 
            attempts++;
            Console.Write(num + " ");
        }
        while (num != 7);
        Console.WriteLine($"\n\nЧисло 7 получено! Потребовалось попыток: {attempts}");
        Console.ReadKey();
    }
}