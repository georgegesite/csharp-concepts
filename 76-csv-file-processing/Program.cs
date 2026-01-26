File.WriteAllText("data.csv", "Name,Age\nAlice,25");
Console.WriteLine("CSV written");

// Read and display
var lines = File.ReadAllLines("data.csv");
foreach (var line in lines)
    Console.WriteLine(line);

File.Delete("data.csv");
