// A positional record class generates properties, value-based equality, and readable text output.
// Two Person records with the same Name and Age compare equal. The generated properties are
// init-only, and a with expression can create a copy with selected values changed.

var person = new Person("Alice", 25);
Console.WriteLine(person);

record Person(string Name, int Age);
