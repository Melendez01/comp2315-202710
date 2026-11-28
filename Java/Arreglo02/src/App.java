public class App {
    public static void main(String[] args) throws Exception 
    {
        // Crear un arreglo con cinco precios
        int[] precios = {10, 15, 20, 25, 30};

        // Recorrer el arreglo utilizando length
        for (int i = 0; i < precios.length; i++) 
        {

            // Mostrar cada precio
            System.out.println("Precio: $" + precios[i]);
        }
    }
}
