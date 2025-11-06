public interface IWorker
{
    void Work();
    void Eat();
}
public class Human : IWorker
{
    public void Work() => Console.WriteLine("Human is working...");
    public void Eat() => Console.WriteLine("Human is eating...");
}
public class Robot : IWorker
{
    public void Work() => Console.WriteLine("Robot is working...");
    public void Eat() => throw new NotImplementedException(); // Robot không cần ăn
}