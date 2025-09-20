using System;
using System.Diagnostics;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;

Console.Write("Ввести число n: ");
if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
{
    Console.WriteLine($"Першi {n} чисел Фiбоначчi:");
    for (int i = 0; i < n; i++)
    {
        Console.WriteLine(Fibonacci(i));
    }
}
else
{
    Console.WriteLine("Введiть невiд'ємне число: ");
}

static long Fibonacci(int n)
{
    if (n == 0) return 0;
    if (n == 1) return 1;

    long a = 0, b = 1;
    for (int i = 2; i <= n; i++)
    {
        long temp = a + b;
        a = b;
        b = temp;
    }
    return b;
}