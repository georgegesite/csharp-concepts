File.WriteAllText("output.txt", "Hello, File!");
Console.WriteLine("File written");

// Clean up
File.Delete("output.txt");
