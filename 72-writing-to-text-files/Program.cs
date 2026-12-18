// WriteAllText creates a new file or overwrites an existing one. This relative path is in the
// working directory. The sample deletes the file after writing it. Use AppendAllText when you
// want to add to existing text.

File.WriteAllText("output.txt", "Hello, File!");
Console.WriteLine("File written");

// Clean up
File.Delete("output.txt");
