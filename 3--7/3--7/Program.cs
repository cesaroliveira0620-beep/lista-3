using System;

class Program
{
    static void Main()
    {
        for (int t = 1; t <= 20; t++)
        {
            Console.WriteLine("Tabuada do " + t);

            for (int i = 1; i <= 10; i++)
            {
                int r = t * i;
                Console.WriteLine(t + " x " + i + " = " + r);
            }

        }
    }
}