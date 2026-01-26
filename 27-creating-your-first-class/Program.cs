Person person = new Person { Name = "Alice", Age = 25 };
Console.WriteLine($"{person.Name}, {person.Age}");

class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
