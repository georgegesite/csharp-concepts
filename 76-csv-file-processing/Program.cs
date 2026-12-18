// CSV represents records with fields separated by commas. This sample writes one header and one
// record, then prints the raw lines. A CSV parser is needed to handle quoted commas, escaped
// quotes, and fields containing line breaks.

File.WriteAllText("data.csv", "Name,Age\nAlice,25");
Console.WriteLine("CSV written");

// Read and display
var lines = File.ReadAllLines("data.csv");
foreach (var line in lines)
    Console.WriteLine(line);

File.Delete("data.csv");
