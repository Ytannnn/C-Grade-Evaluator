using System.Globalization;

namespace StudentGradeEvaluator;

internal class Program
{
    private const decimal QuizWeight = 0.30m;
    private const decimal MidtermWeight = 0.30m;
    private const decimal FinalExamWeight = 0.40m;
    private const decimal PassingGrade = 75m;
    private const decimal MinGrade = 0m;
    private const decimal MaxGrade = 100m;

    private static void Main()
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("     Student Grade Evaluation System     ");
        Console.WriteLine("=========================================");

        bool evaluateAnother;
        do
        {
            Console.WriteLine();
            string? studentName = ReadStudentName();
            if (studentName is null)
            {
                break;
            }

            decimal? quizGrade = ReadGrade("Quiz");
            if (quizGrade is null)
            {
                break;
            }

            decimal? midtermGrade = ReadGrade("Midterm Examination");
            if (midtermGrade is null)
            {
                break;
            }

            decimal? finalExamGrade = ReadGrade("Final Examination");
            if (finalExamGrade is null)
            {
                break;
            }

            decimal finalGrade = ComputeFinalGrade(quizGrade.Value, midtermGrade.Value, finalExamGrade.Value);
            string academicStanding = GetAcademicStanding(finalGrade);
            string status = GetStatus(finalGrade);

            DisplayEvaluation(studentName, quizGrade.Value, midtermGrade.Value, finalExamGrade.Value, finalGrade, academicStanding, status);

            evaluateAnother = AskToEvaluateAnother();
        }
        while (evaluateAnother);

        Console.WriteLine();
        Console.WriteLine("Thank you for using the Student Grade Evaluation System.");
    }

    private static string? ReadStudentName()
    {
        while (true)
        {
            Console.Write("Enter student's full name: ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            string trimmed = input.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                return trimmed;
            }

            Console.WriteLine("Error: Student name cannot be empty. Please try again.");
        }
    }

    private static decimal? ReadGrade(string assessmentName)
    {
        const NumberStyles gradeNumberStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

        while (true)
        {
            Console.Write($"Enter {assessmentName} grade (0-100): ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (!decimal.TryParse(input.Trim(), gradeNumberStyle, CultureInfo.InvariantCulture, out decimal grade))
            {
                Console.WriteLine("Error: Invalid input. Please enter a numeric value.");
                continue;
            }

            if (grade < MinGrade || grade > MaxGrade)
            {
                Console.WriteLine($"Error: Grade must be between {MinGrade} and {MaxGrade}. Please try again.");
                continue;
            }

            return grade;
        }
    }

    private static decimal ComputeFinalGrade(decimal quiz, decimal midterm, decimal finalExam)
    {
        return (quiz * QuizWeight) + (midterm * MidtermWeight) + (finalExam * FinalExamWeight);
    }

    private static string GetAcademicStanding(decimal finalGrade)
    {
        if (finalGrade >= 90m)
        {
            return "Excellent";
        }

        if (finalGrade >= 85m)
        {
            return "Very Good";
        }

        if (finalGrade >= 80m)
        {
            return "Good";
        }

        if (finalGrade >= 75m)
        {
            return "Satisfactory";
        }

        return "Failed";
    }

    private static string GetStatus(decimal finalGrade)
    {
        return finalGrade >= PassingGrade ? "PASSED" : "FAILED";
    }

    private static void DisplayEvaluation(
        string studentName,
        decimal quiz,
        decimal midterm,
        decimal finalExam,
        decimal finalGrade,
        string academicStanding,
        string status)
    {
        Console.WriteLine();
        Console.WriteLine("---------- Evaluation Summary -----------");
        Console.WriteLine($"Student Name     : {studentName}");
        Console.WriteLine($"Quiz (30%)       : {quiz.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Midterm (30%)    : {midterm.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final Exam (40%) : {finalExam.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"Final Grade      : {finalGrade.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Academic Standing: {academicStanding}");
        Console.WriteLine($"Result           : {status}");
        Console.WriteLine("-----------------------------------------");
    }

    private static bool AskToEvaluateAnother()
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write("Evaluate another student? (Y/N): ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return false;
            }

            string choice = input.Trim().ToUpperInvariant();
            if (choice is "Y" or "YES")
            {
                return true;
            }

            if (choice is "N" or "NO")
            {
                return false;
            }

            Console.WriteLine("Error: Please enter Y (Yes) or N (No).");
        }
    }
}
