// A Dictionary<TKey, TValue> maps each unique key to a value. Here the keys are names and the
// values are ages.

Dictionary<string, int> ages = new Dictionary<string, int>();

// Assigning through the indexer adds a new key or replaces its value. Add requires a new key and
// throws if it already exists.
ages["Mia"] = 25;
Console.WriteLine("Added Mia: 25");

ages.Add("Leo", 30);
Console.WriteLine("Added Leo: 30");

// Reading through the indexer throws for a missing key. ContainsKey checks existence. TryGetValue
// checks and retrieves the value in one operation.
int miasAge = ages["Mia"];
Console.WriteLine($"Mia's age: {miasAge}");

bool containsKey = ages.ContainsKey("Leo");
Console.WriteLine($"Contains Leo: {containsKey}");

int leosAge;
bool success = ages.TryGetValue("Leo", out leosAge);
Console.WriteLine($"TryGetValue Leo - Success: {success}, Age: {leosAge}");

// A failed TryGetValue returns false and gives the out variable its default value. Here 0
// represents a missing result only when the returned bool is false.
int unknownAge;
bool failed = ages.TryGetValue("Kai", out unknownAge);
Console.WriteLine($"TryGetValue Kai - Success: {failed}, Age: {unknownAge} ");
