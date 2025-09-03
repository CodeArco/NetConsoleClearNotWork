class Program
{
    static void Main()
    {
        while (true)
        {
            // Imprime varias líneas (simula contenido previo)
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("Línea " + i);
            }

            Console.WriteLine("Presiona una tecla para limpiar...");
            Console.WriteLine("Press a key to clear...");
            Console.ReadLine();

            // Limpia solo la ventana visible
            Console.Clear();
            Console.WriteLine("\x1b[3J");

            Console.WriteLine("La pantalla se ha limpiado, pero si haces scroll hacia arriba, verás las líneas previas en muchas terminales.");
            Console.WriteLine("The screen has been cleared, but if you scroll up, you'll see the previous lines on many terminals.");
            Console.ReadLine();
        }
    }
}