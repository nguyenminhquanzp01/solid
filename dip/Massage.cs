public interface IMessageService
{
    void Send(string message);
}
public class EmailService : IMessageService
{
    public void Send(string message)
    {
        Console.WriteLine("Sending Email: " + message);
    }
}
public class SMSService : IMessageService
{
    public void Send(string message)
    {
        Console.WriteLine("Sending SMS: " + message);
    }
}
public class Notification
{
    private readonly IMessageService _messageService;
    // Inject qua constructor (Dependency Injection)
    public Notification(IMessageService messageService)
    {
        _messageService = messageService;
    }
    public void Notify(string message)
    {
        _messageService.Send(message);
    }
}