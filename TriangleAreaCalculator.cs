using System;

public class TriangleAreaCalculator
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bienvenido al calculador de área de un triángulo.");

        // Solicitar la base del triángulo
        Console.Write("Por favor, introduce la longitud de la base del triángulo: ");
        string baseInput = Console.ReadLine();
        double triangleBase;

        // Validar la entrada de la base
        while (!double.TryParse(baseInput, out triangleBase) || triangleBase <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número positivo para la base.");
            Console.Write("Por favor, introduce la longitud de la base del triángulo: ");
            baseInput = Console.ReadLine();
        }

        // Solicitar la altura del triángulo
        Console.Write("Por favor, introduce la altura del triángulo: ");
        string heightInput = Console.ReadLine();
        double triangleHeight;

        // Validar la entrada de la altura
        while (!double.TryParse(heightInput, out triangleHeight) || triangleHeight <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número positivo para la altura.");
            Console.Write("Por favor, introduce la altura del triángulo: ");
            heightInput = Console.ReadLine();
        }

        // Calcular el área
        double area = 0.5 * triangleBase * triangleHeight;

        // Mostrar el resultado
        Console.WriteLine($"El área del triángulo con base {triangleBase} y altura {triangleHeight} es: {area}");

        Console.WriteLine("Presiona cualquier tecla para salir.");
        Console.ReadKey();
    }
}
