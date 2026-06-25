using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o primeiro valor: ");
        double n1 = double.Parse(Console.ReadLine());

        Console.Write("Digite o segundo valor (maior que o primeiro): ");
        double n2 = double.Parse(Console.ReadLine());

        while (n2 <= n1)
        {
            Console.Write("Erro. O segundo deve ser maior. Tenta de novo: ");
            n2 = double.Parse(Console.ReadLine());
        }
    }
}