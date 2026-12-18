// A variable gives a value a name and a type. Here int allows whole numbers, and = assigns the
// initial value 25.

int age = 25;
Console.WriteLine($"Age: {age}");
// Assigning again updates the same variable. In a $"..." string, {age} reads its current value
// each time.
age = 26;
Console.WriteLine($"New Age: {age}");
