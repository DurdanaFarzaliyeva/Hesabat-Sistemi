namespace ConsoleApp18;

internal class Reports
{
    public static void GenerateSalesReport(List<int> sales)
    {
        if (sales.Count == 0)
        {
            Console.WriteLine("Melumat yoxdur");
            return;
        }

        double average = sales.Average();
        Console.WriteLine($"Satishlarin ortalamasi: {average:F2}");
    }

    public static void GenerateEmployeeReport(List<string> employees)
    {
        Console.WriteLine($"Ishchilerin sayi: {employees.Count}");
        Console.WriteLine("Ishciler:");
        foreach (var emp in employees)
        {
            Console.WriteLine($"- {emp}");
        }
    }

    public static void GenerateErrorReport(List<string> errors)
    {
        if (errors.Count == 0)
        {
            Console.WriteLine("Error yoxdur.");
            return;
        }

        Console.WriteLine("Error listi:");
        foreach (var err in errors)
        {
            Console.WriteLine($"{err}");
        }
    }
}
