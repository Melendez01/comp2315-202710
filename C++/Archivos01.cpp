#include <iostream>
#include <fstream>  // Manejo de archivos

using namespace std;

int main()
{
    // Crear y abrir un archivo para escritura
    ofstream archivo("mensaje.txt");

    // Escribir dentro del archivo
    archivo << "Hola, bienvenidos al curso de C++";

    // Cerrar el archivo
    archivo.close();

    cout << "Archivo creado exitosamente";

    return 0;
}