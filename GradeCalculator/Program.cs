using System;

class GradeCalculator
{
    static void Main()
    {
        Console.WriteLine("=== Grade Calculator ===");
        
        while (true)
        {
            int grade = GetValidGrade();
            char letterGrade = CalculateLetterGrade(grade);
            
            Console.ForegroundColor = GetGradeColor(letterGrade);
            Console.WriteLine($"Letter Grade: {letterGrade}");
            Console.ResetColor();

            if (!AskToContinue())
                break;
        }
    }

    static int GetValidGrade()
    {
        while (true)
        {
            Console.Write("Enter numerical grade (0-100): ");
            string? input = Console.ReadLine();
            
            if (input != null && int.TryParse(input, out int grade) && grade >= 0 && grade <= 100)
                return grade;
            
            Console.WriteLine("Invalid input! Please enter a number between 0 and 100.");
        }
    }

    static char CalculateLetterGrade(int grade)
    {
        return grade switch
        {
            >= 90 => 'A',
            >= 80 => 'B',
            >= 70 => 'C',
            >= 60 => 'D',
            _ => 'F'
        };
    }

    static ConsoleColor GetGradeColor(char letterGrade)
    {
        return letterGrade switch
        {
            'A' => ConsoleColor.Green,
            'B' => ConsoleColor.Blue,
            'C' => ConsoleColor.Yellow,
            'D' => ConsoleColor.Magenta,
            'F' => ConsoleColor.Red,
            _ => ConsoleColor.White
        };
    }

    static bool AskToContinue()
    {
        Console.Write("Calculate another grade? (y/n): ");
        string? response = Console.ReadLine();
        return !string.IsNullOrEmpty(response) && response.Trim().ToLower() == "y";
    }
}
