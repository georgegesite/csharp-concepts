Person person = new Person("Alice");
Console.WriteLine(person.Name);

class Person
{
    public string Name { get; set; }
    public Person(string name) => Name = name;
}
