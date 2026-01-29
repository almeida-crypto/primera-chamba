using System;

public class Triangle
{
    public double Base { get; }
    public double Height { get; }

    public Triangle(double @base, double height)
    {
        if (@base <= 0)
        {
            throw new ArgumentException("La base debe ser un número positivo.", nameof(@base));
        }
        if (height <= 0)
        {
            throw new ArgumentException("La altura debe ser un número positivo.", nameof(height));
        }
        Base = @base;
        Height = height;
    }

    public double CalculateArea()
    {
        return 0.5 * Base * Height;
    }
}

public class TriangleAreaCalculator
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bienvenido al calculador de área de un triángulo.");

        double triangleBase = ReadValidInput("Por favor, introduce la longitud de la base del triángulo: ");
        double triangleHeight = ReadValidInput("Por favor, introduce la altura del triángulo: ");

        try
        {
            var triangle = new Triangle(triangleBase, triangleHeight);
            double area = triangle.CalculateArea();
            Console.WriteLine($"El área del triángulo con base {triangleBase} y altura {triangleHeight} es: {area}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Presiona cualquier tecla para salir.");
        Console.ReadKey();
    }

    private static double ReadValidInput(string prompt)
    {
        double value;
        Console.Write(prompt);
        string input = Console.ReadLine();
        while (!double.TryParse(input, out value) || value <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número positivo.");
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return value;
    }
}