Employee e1 = new Employee("Akif Babazade", 500, "KiberTehlukesizlik", 1200);
Employee e2 = new Employee("Murad Esgerov", 501, "Proqramlasdirma", 1000);
Employee e3 = new Employee("Ali Bayramov", 503, "AI", 1500);

e1.IncreaseSalary(100);
e2.IncreaseSalary(100);
e3.IncreaseSalary(100);

e1.ShowInfo();
e2.ShowInfo();
e3.ShowInfo();

public class Employee
{
    private string name;
    private int id;
    private string department;
    private decimal salary;

    public Employee(string name, int id, string department, decimal salary)
    {
        this.name = name;
        this.id = id;
        this.department = department;
        this.salary = salary;
    }

    public void IncreaseSalary(decimal amount)
    {
        salary = salary + amount;
    }

    public decimal CalculateAnnualSalary()
    {
        return salary * 12;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Name: {name}, ID: {id}, Department: {department}, Salary: {salary}, Annual: {CalculateAnnualSalary()}");
    }
}
