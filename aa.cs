using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string path = "numbers.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("файл не найден");
            return;
        }

        List<int> numbers = File.ReadAllLines(path)
                                .Select(int.Parse)
                                .ToList();

        var parallelNumbers = numbers.AsParallel();

        int sum = parallelNumbers.Sum();

        long product = parallelNumbers.Aggregate(
            1L,
            (acc, x) => acc * x
        );

        double average = parallelNumbers.Average();

        int max = parallelNumbers.Max();
        int min = parallelNumbers.Min();

        int uniqueCount = parallelNumbers.Distinct().Count();

        Console.WriteLine($"сумма: {sum}");
        Console.WriteLine($"добуток: {product}");
        Console.WriteLine($"среднее: {average}");
        Console.WriteLine($"максимум: {max}");
        Console.WriteLine($"минимум: {min}");
        Console.WriteLine($"уникальных значений: {uniqueCount}");
    }
}
