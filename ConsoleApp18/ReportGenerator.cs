namespace ConsoleApp18;

internal class ReportGenerator <T>
{
    public delegate void ReportHandler(T data);

    public ReportHandler Generate;

    public void GenerateReport(T data)
    {
        if (Generate != null) Generate(data);
        else Console.WriteLine("Heç bir hesabat metodu təyin edilməyib.");
    }
}
