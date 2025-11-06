public class EmailServiceViolation
{
    public void SendEmail(string message)
    {
        Console.WriteLine("Sending Email: " + message);
    }
}
public class NotificationViolation
{
    private EmailServiceViolation _emailService = new EmailServiceViolation(); // ❌ Phụ thuộc trực tiếp

    public void Notify(string message)
    {
        _emailService.SendEmail(message);
    }
}