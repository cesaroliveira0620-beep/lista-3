using System;

class Program
{
    static void Main()
    {
        int soma = 0;
        for (int i = 1; i <= 100; i++)
        {
            soma = soma + i;
        }
        Console.Write("A soma dels resulta em: ");
        Console.WriteLine(soma);
    }
}