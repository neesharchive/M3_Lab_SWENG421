using System;

// Blacksmith
class Blacksmith : Employee
{
    public Blacksmith(string name, int age) : base(name, age, "Blacksmith", 35000m) { }

    private void perform(Task t)
    {
        Console.WriteLine($"[Perform] {Name} performed Task {t.Id}: {t.Description} (due {t.DueDate:yyyy-MM-dd})");
    }

    public void PerformTask(Task t) => perform(t);
}
