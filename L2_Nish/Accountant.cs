using System;

// Accountant with an optional sender delegate (for acting when owner is out)
class Accountant : Employee
{
    private ISend senderDelegate; // delegation target (usually the Owner)

    public Accountant(string name, int age) : base(name, age, "Accountant", 45000m) { }

    private void update(Employee target, decimal delta)
    {
        target.SetSalary(target.Salary + delta);
        Console.WriteLine($"[UpdateSalary] {Name} updated {target.Name}'s salary by {delta}. New salary: {target.Salary}");
    }

    public void UpdateSalary(Employee target, decimal delta) => update(target, delta);

    // delegation wiring
    public void SetSenderDelegate(ISend d) { senderDelegate = d; }
    public void ForwardSend(System.Collections.Generic.IEnumerable<Employee> recipients, string msg)
    {
        senderDelegate?.SendTo(recipients, msg);
    }
}
