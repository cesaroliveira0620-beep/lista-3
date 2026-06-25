using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Os 30 primeiros digitos da sequencia são"); 
           
        int a = 1;
        int b = 1;

        Console.WriteLine(a);
        Console.WriteLine(b);

        for (int i = 3; i <= 30; i++)
        {
            int c = a + b;
            Console.WriteLine(c);
            a = b;
            b = c;
        }
    }
}