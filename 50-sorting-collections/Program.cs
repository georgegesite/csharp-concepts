List<Person> people = new List<Person>
{
    new Person { Name = "Charlie", Age = 30 },
    new Person { Name = "Alice", Age = 25 },
    new Person { Name = "Bob", Age = 30 }
};
Console.WriteLine($"Original: {string.Join(", ", people.Select(p => p.Name))}");

people.Sort((a, b) => a.Name.CompareTo(b.Name));
Console.WriteLine($"Sorted by name: {string.Join(", ", people.Select(p => p.Name))}");

var sortedPeople = people
    .OrderBy(p => p.Age)
    .ThenBy(p => p.Name);
Console.WriteLine($"OrderBy Age, ThenBy Name: {string.Join(", ", sortedPeople.Select(p => $"{p.Name} ({p.Age})"))}");

var reverseSorted = people
    .OrderByDescending(p => p.Name);
Console.WriteLine($"Reverse sorted: {string.Join(", ", reverseSorted.Select(p => p.Name))}");

class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
