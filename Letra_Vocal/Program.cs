using System;

public class ValidadorVocal
{
    // Método para validar si un carácter es una vocal
    public static bool EsVocal(char letra)
    {
        // Convertir la letra a minúscula para hacer la comparación más sencilla
        letra = char.ToLower(letra);

        // Arreglo unidimensional con las vocales en minúscula
        char[] vocales = { 'a', 'e', 'i', 'o', 'u' };

        // Recorrer el arreglo de vocales con un bucle for
        for (int i = 0; i < vocales.Length; i++)
        {
            // Si la letra ingresada es igual a alguna de las vocales en el arreglo
            if (letra == vocales[i])
            {
                // Devolver verdadero, indicando que es una vocal
                return true;
            }
        }
        // Si el bucle termina sin encontrar una coincidencia, devolver falso
        return false;
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Ingresa una letra:");
        // Leer la letra ingresada por el usuario y obtener el primer carácter
        char letraIngresada = Console.ReadLine()[0];

        // Llamar al método de validación
        if (EsVocal(letraIngresada))
        {
            Console.WriteLine($"La letra '{letraIngresada}' es una vocal.");
        }
        else
        {
            Console.WriteLine($"La letra '{letraIngresada}' NO es una vocal.");
        }
    }
}