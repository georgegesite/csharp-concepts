// Usage
Person person1 = new Person { Name = "Alice", Age = 30 };
Person person2 = new Person { Name = "Alice", Age = 30 };
Person person3 = new Person { Name = "Bob", Age = 25 };

// WriteLine uses ToString to display a Person. In this class, Equals compares Name and Age, while
// the default == operator compares object references.
Console.WriteLine(person1);  // Person: Alice, Age: 30
Console.WriteLine(person1.Equals(person2));  // True (same content)
Console.WriteLine(person1 == person2);       // False (different references)
Console.WriteLine(person1.Equals(person3));  // False (different content)

// Works correctly in collections
// Equal objects must have equal hash codes. HashSet uses a hash code to narrow the search and
// Equals to confirm a match. Keep equality fields stable while an object is in a hash-based
// collection.
var set = new HashSet<Person> { person1, person2 };
Console.WriteLine(set.Count);  // 1 (duplicates removed due to GetHashCode/Equals)

class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    // Override ToString for meaningful output
    public override string ToString() => $"Person: {Name}, Age: {Age}";

    // Override Equals to compare content
    public override bool Equals(object? obj)
    {
        if (obj is Person other)
            return Name == other.Name && Age == other.Age;
        return false;
    }

    // Override GetHashCode when overriding Equals
    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age);
    }
}
