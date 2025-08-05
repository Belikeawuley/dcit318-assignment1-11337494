using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.WriteLine("=== Ticket Price Calculator ===");
        
        while (true)
        {
            int age = GetValidAge();
            decimal price = CalculateTicketPrice(age);
            
            Console.WriteLine($"Ticket price: {price:C}");
            Console.WriteLine($"Category: {GetTicketCategory(age)}");

            if (!AskToContinue())
                break;
        }
    }

    static int GetValidAge()
    {
        while (true)
        {
            Console.Write("Enter your age: ");
            string? input = Console.ReadLine(); // Nullable string
            
            if (input != null && int.TryParse(input, out int age) && age > 0)
                return age;
            
            Console.WriteLine("Invalid input! Please enter a positive number.");
        }
    }

    static decimal CalculateTicketPrice(int age)
    {
        return age <= 12 || age >= 65 ? 7.00m : 10.00m;
    }

    static string GetTicketCategory(int age)
    {
        if (age <= 12) return "Child";
        if (age >= 65) return "Senior";
        return "Standard";
    }

    static bool AskToContinue()
    {
        Console.Write("Calculate another ticket? (y/n): ");
        string? response = Console.ReadLine(); // Nullable string
        return !string.IsNullOrEmpty(response) && response.Trim().ToLower() == "y";
    }
}
