using System.Text.Json;

// Example using built-in JSON (similar to Newtonsoft.Json from NuGet)
// NuGet restores external packages declared in a project's PackageReference entries, including
// their dependencies. This example uses the JSON serializer included with .NET. An external
// package would be declared in the project file first.
var json = JsonSerializer.Serialize(new { Name = "Alice" });
Console.WriteLine(json);
