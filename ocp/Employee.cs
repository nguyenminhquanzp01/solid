public abstract class Employee
{
    public string Name { get; set; }
    public abstract double CalculateSalary();
}
public class FullTimeEmployee : Employee
{
    public override double CalculateSalary() => 5000;
}
public class ContractEmployee : Employee
{
  public override double CalculateSalary() => 3000;
}

public class SalaryCalculator
{
    public double CalculateSalary(Employee emp)
    {
        return emp.CalculateSalary();
    }
}