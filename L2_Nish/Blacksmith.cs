using System;

// Helper delegate interface used only by Blacksmith to delegate performing when out
interface IPerformDelegate
{
    void Perform(Blacksmith taskOwner, Task t);
}

// Blacksmith can perform itself or delegate to a helper injected by Company
class Blacksmith : Employee
{
    private IPerformDelegate helperDelegate; // delegation target when owner is out

    public Blacksmith(string name, int age) : base(name, age, "Blacksmith", 35000m) { }

    private void perform(Task t)
    {
        Console.WriteLine($"[Perform] {Name} performed Task {t.Id}: {t.Description} (due {t.DueDate:yyyy-MM-dd})");
    }

    public void PerformTask(Task t)
    {
        if (helperDelegate != null)
        {
            // delegate actual work to the helper
            helperDelegate.Perform(this, t);
        }
        else
        {
            perform(t);
        }
    }

    // set/clear delegation target
    public void SetHelperDelegate(IPerformDelegate d) { helperDelegate = d; }
    public void ClearHelperDelegate() { helperDelegate = null; }
}
