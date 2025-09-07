using System;
using System.Collections.Generic;

// Mediator class for rules and interactions
class Company
{
    private readonly Owner owner;
    private readonly List<Employee> employees = new List<Employee>();
    private readonly HashSet<Person> outOfTown = new HashSet<Person>();
    private readonly Dictionary<Person, int> extraWorkCount = new Dictionary<Person, int>();

    public Company(Owner owner) { this.owner = owner; }
    public void Add(Employee e) => employees.Add(e);

    public void SetOutOfTown(Person p, bool flag)
    {
        if (flag) outOfTown.Add(p); else outOfTown.Remove(p);
    }

    private bool CanTakeExtra(Person p)
    {
        extraWorkCount.TryGetValue(p, out int c);
        return c < 1;
    }

    private void CountExtra(Person p)
    {
        extraWorkCount.TryGetValue(p, out int c);
        extraWorkCount[p] = c + 1;
    }

    public void Send(Person sender, IEnumerable<Employee> recipients, string msg)
    {
        if (sender is Owner) { owner.SendTo(recipients, msg); return; }
        if ((sender is Manager || sender is Accountant) && outOfTown.Contains(owner) && CanTakeExtra(sender))
        {
            owner.SendTo(recipients, "[Acting for Owner] " + msg);
            CountExtra(sender);
            return;
        }
        Console.WriteLine("[Denied] Only Owner or delegate can send.");
    }

    public void Evaluate(Person evaluator, Employee target, int score)
    {
        if (evaluator is Manager mgr && (target is Accountant || target is Blacksmith))
        {
            mgr.Evaluate(target, score); return;
        }
        if (evaluator is Owner && outOfTown.Count > 0)
        {
            Console.WriteLine($"[Owner-Eval] {evaluator.Name} evaluated {target.Name} with score {score}"); return;
        }
        Console.WriteLine("[Denied] Evaluation not allowed.");
    }

    public void UpdateSalary(Person actor, Employee target, decimal delta)
    {
        if (actor is Accountant acct) { acct.UpdateSalary(target, delta); return; }
        Console.WriteLine("[Denied] Only Accountant can update salary.");
    }

    public void Perform(Person actor, Employee taskOwner, Task t)
    {
        if (actor == taskOwner && actor is Blacksmith b) { b.PerformTask(t); return; }
        if (taskOwner is Blacksmith && outOfTown.Contains(taskOwner) && actor is Employee && CanTakeExtra(actor))
        {
            Console.WriteLine($"[Assist-Perform] {actor.Name} helped {taskOwner.Name} perform Task {t.Id}: {t.Description}");
            CountExtra(actor); return;
        }
        Console.WriteLine("[Denied] Perform not allowed.");
    }
}
