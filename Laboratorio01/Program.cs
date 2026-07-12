using System;

class Program
{
    static void Main()
    {
        const int MAX_MATERIAS = 6; //  maximo de materias permitidas

        Console.WriteLine("=== REGISTRO DE ESTUDIANTE === ");

        Console.Write("Nombre completo: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        Console.Write("Carrera: ");
        string carrera = Console.ReadLine()!;

        Console.Write("Carnet: ");
        string carnet = Console.ReadLine()!;

        Console.Write("Correo electrónico: ");
        string correo = Console.ReadLine()!;

        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine()!;

        Console.Write("Promedio actual: ");
        double promedio = Convert.ToDouble(Console.ReadLine());

        Console.Write("Materias inscritas: ");
        int materias = Convert.ToInt32(Console.ReadLine());

        // Procesamiento
        int edadFutura = edad + 5;
        bool puedeInscribir = materias < MAX_MATERIAS;

        // Salida
        Console.WriteLine($"¡Bienvenido/a, {nombre}!");
        Console.WriteLine("========== RESUMEN ==========");
        Console.WriteLine($"Nombre:            {nombre}");
        Console.WriteLine($"Edad actual:       {edad} años");
        Console.WriteLine($"Edad en 5 años:    {edadFutura} años");
        Console.WriteLine($"Carrera:           {carrera}");
        Console.WriteLine($"Carnet:            {carnet}");
        Console.WriteLine($"Correo:            {correo}");
        Console.WriteLine($"Teléfono:          {telefono}");
        Console.WriteLine($"Promedio:          {promedio}");
        Console.WriteLine($"Materias inscritas:{materias} / {MAX_MATERIAS}"); // muestra  el número de materias inscritas y el máximo permitido
        Console.WriteLine("==============================");
        Console.WriteLine(puedeInscribir
            ? "Sí puede inscribir más materias."                           
            : "No puede inscribir más materias (llegó al máximo).");      
    }
}
