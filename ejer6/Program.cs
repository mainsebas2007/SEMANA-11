using Microsoft.Win32;
using System;


namespace ejer6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] productos = new string[5];

            for (int registro = 0; registro < productos.Length; registro++)
            {
                Console.WriteLine("Ingrese producto: ");
                string pro = Console.ReadLine();
                bool rep = false;

                for (int j = 0; j < pro.Length; j++)
                {
                    if (productos[j] == pro)
                    {
                        Console.WriteLine("Producto ya existente.\n");
                        rep = true;
                        break;
                    }
                }

                if (rep == false)
                {
                    productos[0] = pro;
                    registro++;
                    
                }
            }

            Console.WriteLine("\nLista de productos: ");
            foreach (string i in productos)
                Console.WriteLine(i);
        }
    }
}
