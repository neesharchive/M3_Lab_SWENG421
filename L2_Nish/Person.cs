// Base class for all people
abstract class Person
{
    private string name;
    private int age;
    private string title;

    protected Person(string name, int age, string title)
    {
        this.name = name;
        this.age = age;
        this.title = title;
    }

    public string Name => name;
    public int Age => age;
    public string Title => title;
}
