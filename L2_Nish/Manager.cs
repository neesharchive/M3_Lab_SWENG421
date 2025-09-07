using System;

// Manager
class Manager : Employee
{
    public Manager(string name, int age) : base(name, age, "Manager", 50000m) { }

    private void evaluate(Employee target, int score)
    {
        Console.WriteLine($"[Evaluate] {Name} evaluated {target.Name} with score {score}");
    }

    public void Evaluate(Employee target, int score) => evaluate(target, score);
}
