using System.Text.Json;

// Serialization converts an object's data into text suitable for storage or transfer. Serialize
// writes the anonymous object's public properties as JSON, with Name as a string and Age as a
// number.
var person = new { Name = "Alice", Age = 25 };
string json = JsonSerializer.Serialize(person);
Console.WriteLine(json);
