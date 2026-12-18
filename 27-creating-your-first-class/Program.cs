// A class defines which data and operations its instances have. This object initializer creates a
// Person and assigns its Name and Age properties through their setters.

Person person = new Person { Name = "Alice", Age = 25 };
Console.WriteLine($"{person.Name}, {person.Age}");

class Person
{
    // These are auto-properties. The compiler provides the storage, and the initializer gives
    // Name an empty-string default.
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
