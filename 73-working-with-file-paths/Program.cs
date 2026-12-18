// Path.Combine joins path segments using the platform's separator. It builds a string. The folder
// or file can be absent, and the result here is relative to the working directory.

string path = Path.Combine("folder", "file.txt");
Console.WriteLine($"Path: {path}");
