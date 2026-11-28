using System;

namespace ArregloBidimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un arreglo de 2 filas y 3 columnas
            int[,] ventas = 
            {
                {100, 150, 200},
                {120, 180, 250}
            };

            // GetLength(0) indica la cantidad de filas
            for (int i = 0; i < ventas.GetLength(0); i++)
            {
            // GetLength(1) indica la cantidad de columnas
            for (int j = 0; j < ventas.GetLength(1); j++)
            {
                // Mostrar cada valor de la matriz
                Console.Write(ventas[i, j] + " ");
            }

            // Pasar a la siguiente fila
            Console.WriteLine();
            }
        
        }
    }
}
