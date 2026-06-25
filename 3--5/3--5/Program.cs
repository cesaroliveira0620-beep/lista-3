using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um valor positivo: ");
        int v = int.Parse(Console.ReadLine());

        while (v <= 0)
        {
            Console.Write("Erro. Digite um valor positivo: ");
            v = int.Parse(Console.ReadLine());
        }

        for (int i = 1; i <= 10; i++)
        {
            int r = v * i;
            Console.WriteLine(v + " x " + i + " = " + r);
        }
    }
}