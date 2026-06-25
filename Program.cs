using System;

class Program
{
    static void Main()
    {
        double maior = 0;
        double soma = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Digite um valor positivo: ");
            double v = double.Parse(Console.ReadLine());

            while (v <= 0)
            {
                Console.Write("INVALIDO. Digite um valor positivo: ");
                v = double.Parse(Console.ReadLine());
            }

            if (i == 1)
            {
                maior = v;
            }
            else if (v > maior)
            {
                maior = v;
            }

            soma = soma + v;
        }

        double media = soma / 10;

        Console.WriteLine("O maior valor: ");
        Console.Write(maior);
        Console.WriteLine("A soma dos valores: ");
        Console.Write(soma);
        Console.WriteLine("A media aritmetica: ");
        Console.Write(media);
    }
}