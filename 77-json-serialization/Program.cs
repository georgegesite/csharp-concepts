using System.Text.Json;

var person = new { Name = "Alice", Age = 25 };
string json = JsonSerializer.Serialize(person);
Console.WriteLine(json);
