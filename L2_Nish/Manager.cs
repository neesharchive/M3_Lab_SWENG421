using System;

// Manager with an optional sender delegate (for acting when owner is out)
class Manager : Employee
{
    private ISend senderDelegate; // delegation target (usually the Owner)

    public Manager(string name, int age) : base(name, age, "Manager", 50000m) { }

    private void evaluate(Employee target, int score)
    {
        Console.WriteLine($"[Evaluate] {Name} evaluated {target.Name} with score {score}");
    }

    public void Evaluate(Employee target, int score) => evaluate(target, score);

    // delegation wiring
    public void SetSenderDelegate(ISend d) { senderDelegate = d; }
    public void ForwardSend(System.Collections.Generic.IEnumerable<Employee> recipients, string msg)
    {
        senderDelegate?.SendTo(recipients, msg);
    }
}
