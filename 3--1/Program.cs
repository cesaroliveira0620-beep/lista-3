using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um valor positivo: ");
        double v = double.Parse(Console.ReadLine());

        while (v <= 0)
        {
            Console.Write("Erro. Digite um valor positivo: ");
            v = double.Parse(Console.ReadLine());
        }
    }
}