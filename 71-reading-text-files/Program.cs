// Create a sample file first
// The relative path resolves from the working directory. The setup overwrites any file already
// named sample.txt there, and the last line deletes it.
File.WriteAllText("sample.txt", "Hello, World!");

// Read the file
// ReadAllText loads the whole file into one string. For large text files, File.ReadLines lets you
// process one line at a time.
string text = File.ReadAllText("sample.txt");
Console.WriteLine(text);

// Clean up
File.Delete("sample.txt");
