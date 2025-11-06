//ví dụ sai 
public class ReportViolation
{
    public string Title { get; set; }
    public string Content { get; set; }
    // tạo báo cáo
    public void GenerateReport()
    {
        Console.WriteLine("Generating report...");
    }
    // lưu file (logic IO)
    public void SaveToFile(string path)
    {
        File.WriteAllText(path, Content);
    }
    //gửi mail (logic gửi mail)
    public void SendEmail(string email)
    {
        Console.WriteLine($"Sending report to {email}");
    }
}