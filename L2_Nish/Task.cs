using System;

// Task with id, due date, description
class Task
{
    public string Id { get; }
    public DateTime DueDate { get; }
    public string Description { get; }

    public Task(string id, DateTime due, string desc)
    {
        Id = id;
        DueDate = due;
        Description = desc;
    }
}
