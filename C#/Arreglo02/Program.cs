using System;

namespace Arreglo02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un arreglo con cinco precios
            int[] precios = {10, 15, 20, 25, 30};

            // Recorrer el arreglo utilizando Length
            for (int i = 0; i < precios.Length; i++)
            {
                // Mostrar cada precio
                Console.WriteLine("Precio: $" + precios[i]);
            }
        }
    }
}