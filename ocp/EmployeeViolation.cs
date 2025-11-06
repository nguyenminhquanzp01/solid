public class EmployeeViolation
{
  public string Name { get; set; }
  public string Type { get; set; } // "FullTime" hoặc "Contract"
}
public class SalaryCalculatorViolation
{
  public double CalculateSalary(Employee emp)
  {
    if (emp.Type == "FullTime")
    {
      return 5000;
    }
    else if (emp.Type == "Contract")
    {
      return 3000;
    }
    return 0;
  }
}
