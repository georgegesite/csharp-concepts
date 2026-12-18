// A try block contains a file operation that might fail. This catch handles a missing file. Other
// failures, such as a missing directory or denied access, can raise different exceptions that
// this catch lets propagate.

try
{
    File.ReadAllText("nonexistent.txt");
}
catch (FileNotFoundException)
{
    Console.WriteLine("File not found!");
}
