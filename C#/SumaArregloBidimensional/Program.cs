using System;

namespace SumaArregloBidimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ventas de la primera semana
            int[,] A = {{4, 6, 3},
                        {2, 5, 7}};

            // Ventas de la segunda semana
            int[,] B = {{3, 2, 5},
                        {6, 4, 1}};

            // Arreglo para almacenar los resultados
            int[,] C = new int[2,3];

            Console.WriteLine("Total de ventas:");

            // Recorrer las filas
            for (int i = 0; i < A.GetLength(0); i++) 
            {

                // Recorrer las columnas
                for (int j = 0; j < A.GetLength(1); j++) 
                {

                    // Sumar los elementos de la misma posición
                    C[i,j] = A[i,j] + B[i,j];

                    // Mostrar el resultado
                    Console.Write(C[i,j] + " ");
                }

                Console.WriteLine();
            }
        }
    }
}

  