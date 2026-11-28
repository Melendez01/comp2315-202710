using System;

namespace ArregloUnidimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear un arreglo con 5 calificaciones
            int[] notas = {85, 90, 78, 95, 88};

            // Length indica cuántos elementos tiene el arreglo
            // El ciclo comienza en la posición 0
            
            for (int i = 0; i < notas.Length; i++)
            {

                // Mostrar la calificación de cada posición
                Console.WriteLine("Nota: " + notas[i]);
            }
        }
    }
}