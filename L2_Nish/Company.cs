using System;
using System.Collections.Generic;

// Mediator for rules and wiring delegation at runtime
class Company
{
    private readonly Owner owner;
    private readonly List<Employee> employees = new List<Employee>();
    private readonly HashSet<Person> outOfTown = new HashSet<Person>();
    private readonly Dictionary<Person, int> extraWorkCount = new Dictionary<Person, int>();

    // nested helper to avoid adding a new top-level class
    private class HelperPerformer : IPerformDelegate
    {
        private readonly Person helper;
        public HelperPerformer(Person helper) { this.helper = helper; }
        public void Perform(Blacksmith taskOwner, Task t)
        {
            Console.WriteLine($"[Assist-Perform] {helper.Name} helped {taskOwner.Name} perform Task {t.Id}: {t.Description}");
        }
    }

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
        if (sender is Owner)
        {
            owner.SendTo(recipients, msg);
            return;
        }

        if ((sender is Manager m || sender is Accountant a) && outOfTown.Contains(owner) && CanTakeExtra(sender))
        {
            // wire delegation: have manager/accountant forward to Owner via ISend
            if (sender is Manager mm) { mm.SetSenderDelegate(owner); mm.ForwardSend(recipients, "[Acting for Owner] " + msg); }
            else { var aa = (Accountant)sender; aa.SetSenderDelegate(owner); aa.ForwardSend(recipients, "[Acting for Owner] " + msg); }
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
        // owner doing own task
        if (actor == taskOwner && actor is Blacksmith doer)
        {
            doer.ClearHelperDelegate();
            doer.PerformTask(t);
            return;
        }

        // helper path when the task owner (a Blacksmith) is out
        if (taskOwner is Blacksmith ownerSmith && outOfTown.Contains(taskOwner) && actor is Employee && CanTakeExtra(actor))
        {
            // inject delegation target, then call the owner's PerformTask (delegation)
            ownerSmith.SetHelperDelegate(new HelperPerformer(actor));
            ownerSmith.PerformTask(t);
            ownerSmith.ClearHelperDelegate();
            CountExtra(actor);
            return;
        }

        Console.WriteLine("[Denied] Perform not allowed.");
    }
}
