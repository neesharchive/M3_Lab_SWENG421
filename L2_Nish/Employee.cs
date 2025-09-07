// Employee is a kind of Person with salary
abstract class Employee : Person
{
    private decimal salary;

    protected Employee(string name, int age, string title, decimal stipend)
        : base(name, age, title)
    {
        salary = stipend;
    }

    public decimal Salary => salary;
    public void SetSalary(decimal amount) { salary = amount; }
}
