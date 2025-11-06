public class Report
{
    public string Title { get; set; }
    public string Content { get; set; }

    public void GenerateReport()
    {
        Console.WriteLine("Generating report...");
    }
}
public class FileSaver
{
    public void SaveToFile(Report report, string path)
    {
        File.WriteAllText(path, report.Content);
    }
}
public class EmailSender
{
    public void SendEmail(Report report, string email)
    {
        Console.WriteLine($"Sending '{report.Title}' to {email}");
    }
}
