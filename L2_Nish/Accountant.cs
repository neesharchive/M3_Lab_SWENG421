using System;

// Accountant
class Accountant : Employee
{
    public Accountant(string name, int age) : base(name, age, "Accountant", 45000m) { }

    private void update(Employee target, decimal delta)
    {
        target.SetSalary(target.Salary + delta);
        Console.WriteLine($"[UpdateSalary] {Name} updated {target.Name}'s salary by {delta}. New salary: {target.Salary}");
    }

    public void UpdateSalary(Employee target, decimal delta) => update(target, delta);
}
