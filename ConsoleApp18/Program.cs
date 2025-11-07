using ConsoleApp18;

var salesGenerator = new ReportGenerator<List<int>>();
salesGenerator.Generate += Reports.GenerateSalesReport;

var salesData = new List<int> { 1200, 1500, 1800, 900, 2000 };
Console.WriteLine("Satis hesabati");
salesGenerator.GenerateReport(salesData);
Console.WriteLine();
var employeeGenerator = new ReportGenerator<List<string>>();
employeeGenerator.Generate += Reports.GenerateEmployeeReport;

var employees = new List<string> { "Fatima", "Shams", "Edile", "Durdana" };
Console.WriteLine("Isci hesabati");
employeeGenerator.GenerateReport(employees);

Console.WriteLine();
var errorGenerator = new ReportGenerator<List<string>>();
errorGenerator.Generate += Reports.GenerateErrorReport;

var errors = new List<string>();
Console.WriteLine("Xeta hesabati");
errorGenerator.GenerateReport(errors);