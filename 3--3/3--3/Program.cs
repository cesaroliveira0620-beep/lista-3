using System;

class Program
{
    static void Main()
    {
        string valido = "nao";
        string s = "";

        while (valido == "nao")
        {
            Console.Write("Digite o sexo (F/M): ");
            s = Console.ReadLine();

            if (s == "F")
            {
                valido = "sim";
            }
            else if (s == "M")
            {
                valido = "sim";
            }
            else
            {
                Console.WriteLine("INVALIDO. Digite novamente.");
            }
        }
    }
}