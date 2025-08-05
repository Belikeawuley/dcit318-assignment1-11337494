using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("=== Triangle Type Identifier ===");
        
        while (true)
        {
            (double a, double b, double c) = GetValidSides();
            string triangleType = DetermineTriangleType(a, b, c);
            
            Console.WriteLine($"Triangle type: {triangleType}");

            if (!AskToContinue())
                break;
        }
    }

    static (double, double, double) GetValidSides()
    {
        while (true)
        {
            Console.WriteLine("Enter three sides of a triangle:");
            Console.Write("Side 1: ");
            double a = ParsePositiveDouble();
            Console.Write("Side 2: ");
            double b = ParsePositiveDouble();
            Console.Write("Side 3: ");
            double c = ParsePositiveDouble();

            if (IsValidTriangle(a, b, c))
                return (a, b, c);

            Console.WriteLine("Error: These sides cannot form a triangle! Sum of any two sides must be greater than the third.");
        }
    }

    static double ParsePositiveDouble()
    {
        while (true)
        {
            Console.Write("Enter a positive number: ");
            string? input = Console.ReadLine(); // Nullable string
            
            if (input != null && double.TryParse(input, out double result) && result > 0)
                return result;

            Console.Write("Invalid input! Please enter a positive number: ");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    static string DetermineTriangleType(double a, double b, double c)
    {
        if (a == b && b == c)
            return "Equilateral";
        if (a == b || a == c || b == c)
            return "Isosceles";
        return "Scalene";
    }

    static bool AskToContinue()
    {
        Console.Write("Check another triangle? (y/n): ");
        string? response = Console.ReadLine(); // Nullable string
        return !string.IsNullOrEmpty(response) && response.Trim().ToLower() == "y";
    }
}
