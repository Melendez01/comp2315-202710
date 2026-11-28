using System;

namespace Arreglos01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un arreglo con cinco edades
            int[] edades = {18, 20, 19, 22, 21};

            // Mostrar elementos utilizando sus índices
            Console.WriteLine("Primera edad: " + edades[0]);
            Console.WriteLine("Tercera edad: " + edades[2]);
            Console.WriteLine("Última edad: " + edades[4]);
        }
    }
}