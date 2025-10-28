using System;


namespace ejer4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[10];

            for (int i = 0; i < num.Length; i++)
            {
                Console.Write($"Ingrese número {i + 1}: ");
                num[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\nLista de pares: ");
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] % 2 == 0)
                    Console.WriteLine(num[i]);
            }
        }
    }
}
