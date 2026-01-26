Dictionary<string, int> ages = new Dictionary<string, int>();

ages["Mia"] = 25;
Console.WriteLine("Added Mia: 25");

ages.Add("Leo", 30);
Console.WriteLine("Added Leo: 30");

int miasAge = ages["Mia"];
Console.WriteLine($"Mia's age: {miasAge}");

bool containsKey = ages.ContainsKey("Leo");
Console.WriteLine($"Contains Leo: {containsKey}");

int leosAge;
bool success = ages.TryGetValue("Leo", out leosAge);
Console.WriteLine($"TryGetValue Leo - Success: {success}, Age: {leosAge}");

int unknownAge;
bool failed = ages.TryGetValue("Kai", out unknownAge);
Console.WriteLine($"TryGetValue Kai - Success: {failed}, Age: {unknownAge}");
