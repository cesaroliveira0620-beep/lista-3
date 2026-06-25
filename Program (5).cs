using System;

class Program
{
    static void Main()
    {
        string resp = "S";

        while (resp == "S" || resp == "s")
        {
            Console.Write("Digite a quantidade de numeros (N): ");
            int n = int.Parse(Console.ReadLine());

            while (n <= 0 || n >= 20)
            {
                Console.Write("Erro. Deve ser positivo e menor que 20: ");
                n = int.Parse(Console.ReadLine());
            }

            double maior = 0;
            double menor = 0;
            double soma = 0;
            double pos = 0;
            double neg = 0;

            for (int i = 1; i <= n; i++)
            {
                Console.Write("Digite um valor qualquer: ");
                double v = double.Parse(Console.ReadLine());

                if (i == 1)
                {
                    maior = v;
                    menor = v;
                }
                else
                {
                    if (v > maior)
                    {
                        maior = v;
                    }
                    if (v < menor)
                    {
                        menor = v;
                    }
                }

                soma = soma + v;

                if (v > 0)
                {
                    pos = pos + 1;
                }
                else if (v < 0)
                {
                    neg = neg + 1;
                }
            }

            double media = soma / n;
            double p1 = (pos / n) * 100;
            double p2 = (neg / n) * 100;

            Console.Write("Maior valor: ");
            Console.WriteLine(maior);

            Console.Write("Menor valor: ");
            Console.WriteLine(menor);

            Console.Write("Soma dos valores: ");
            Console.WriteLine(soma);

            Console.Write("Media aritmetica: ");
            Console.WriteLine(media);

            Console.Write("Porcentagem de positivos: ");
            Console.Write(p1);
            Console.WriteLine("%");

            Console.Write("Porcentagem de negativos: ");
            Console.Write(p2);
            Console.WriteLine("%");

            Console.Write("Deseja uma nova execucao (S/N)? ");
            resp = Console.ReadLine();
        }
    }
}