// Create a sample file first
File.WriteAllText("sample.txt", "Hello, World!");

// Read the file
string text = File.ReadAllText("sample.txt");
Console.WriteLine(text);

// Clean up
File.Delete("sample.txt");
