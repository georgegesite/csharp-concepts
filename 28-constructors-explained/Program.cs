// A constructor runs during new. Passing "Alice" supplies the name as part of creating this
// Person.

Person person = new Person("Alice");
Console.WriteLine(person.Name);

class Person
{
    public string Name { get; set; }
    // A constructor has the same name as its class and no return type. This one sets Name from
    // the supplied argument.
    public Person(string name) => Name = name;
}
