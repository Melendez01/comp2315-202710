#include <iostream>
using namespace std;

int main() 
{

    // Declaración e inicialización del arreglo bidimensional
    int matriz[2][3] = {{10, 20, 30}, 
                        {40, 50, 60}};

    int suma = 0; //inicializa el acumulador

    cout << endl; 
    cout << "Elementos de la matriz:" << endl;

    // Ciclo para recorrer las filas
    for (int i = 0; i < 2; i++) 
    {

        // Ciclo para recorrer las columnas
        for (int j = 0; j < 3; j++) 
        {

            cout << matriz[i][j] << " ";

            // Acumular los valores de la matriz
            suma = suma + matriz[i][j];
        }

        // Cambiar de línea al terminar cada fila
        cout << endl;
    }

    cout << "Suma de los elementos: " << suma << endl;

    return 0;
}
