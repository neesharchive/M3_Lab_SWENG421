using System;
using System.Collections.Generic;

interface ISend
{
    void SendTo(IEnumerable<Employee> recipients, string msg);
}

class Owner : Person, ISend
{
    public Owner(string name, int age) : base(name, age, "Owner") { }

    private void send(IEnumerable<Employee> recipients, string msg)
    {
        foreach (var r in recipients)
            Console.WriteLine($"[Send] {Name} -> {r.Name}: {msg}");
    }

    public void SendTo(IEnumerable<Employee> recipients, string msg) => send(recipients, msg);
}
