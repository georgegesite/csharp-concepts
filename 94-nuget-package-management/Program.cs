using System.Text.Json;

// Example using built-in JSON (similar to Newtonsoft.Json from NuGet)
var json = JsonSerializer.Serialize(new { Name = "Alice" });
Console.WriteLine(json);
