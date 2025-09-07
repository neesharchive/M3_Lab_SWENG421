using System;
using System.Collections.Generic;

// Test scenarios
class Program
{
    static void Main()
    {
        var craig = new Owner("Craig", 55);
        var company = new Company(craig);

        var john = new Manager("John", 40);
        var mary = new Manager("Mary", 42);
        var jane = new Accountant("Jane", 35);
        var joe = new Accountant("Joe", 36);
        var jack = new Blacksmith("Jack", 30);
        var katie = new Blacksmith("Katie", 29);
        var amy = new Blacksmith("Amy", 28);
        var lin = new Blacksmith("Lin", 31);
        var greg = new Blacksmith("Greg", 33);

        foreach (var e in new Employee[] { john, mary, jane, joe, jack, katie, amy, lin, greg })
            company.Add(e);

        var t1 = new Task("t1", DateTime.Today.AddDays(3), "Forge hinge");
        var t2 = new Task("t2", DateTime.Today.AddDays(4), "Repair latch");
        var t3 = new Task("t3", DateTime.Today.AddDays(5), "Polish gate");

        // Scenario 1
        company.Send(craig, new List<Employee> { john, jane, jack }, "Good Job");

        // Scenario 2
        company.Perform(greg, greg, t1);
        company.SetOutOfTown(amy, true);
        company.Perform(greg, amy, t2);

        // Scenario 3
        company.UpdateSalary(jane, greg, 1000m);
        company.SetOutOfTown(lin, true);
        company.Perform(jane, lin, t3);

        // Scenario 4
        company.SetOutOfTown(john, true);
        company.Evaluate(craig, jack, 4);
        company.Evaluate(mary, katie, 5);
    }
}
