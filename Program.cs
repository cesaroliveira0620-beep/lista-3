using System;

class Program
{
    static void Main()
    {
        string resp = "S";

        while (resp == "S" || resp == "s")
        {
            Console.Write("Digite um valor para calcular o fatorial: ");
            int n = int.Parse(Console.ReadLine());

            while (n < 0)
            {
                Console.Write("Erro. Nao pode ser negativo. Digite novamente: ");
                n = int.Parse(Console.ReadLine());
            }

            int f = 1;
            for (int i = 1; i <= n; i++)
            {
                f = f * i;
            }

            Console.Write("Fatorial: ");
            Console.WriteLine(f);

            Console.Write("Deseja fazer um novo calculo (S/N)? ");
            resp = Console.ReadLine();
        }
    }
}