using System;


namespace ejer3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[5];
            num[0] = 10;
            num[1] = 50;
            num[2] = 6;
            num[3] = 3;
            num[4] = 7;
            num[5] = 20;

            int minimo = num[0];
            int maximo = num[0];

            for (int i = 1; i < num.Length; i++)
            {
                if (num[i] < minimo)
                    minimo = num[i];
                if (num[i] > maximo)
                    maximo = num[i];
            }
            Console.WriteLine("Máximo: " + maximo);
            Console.WriteLine("Minimo: " + minimo);
        }
    }
}
