// CreateDirectory creates missing directories and succeeds if the directory already exists. The
// cleanup call uses the non-recursive Delete overload, which requires logs to be empty.

Directory.CreateDirectory("logs");
Console.WriteLine("Directory created");

// Clean up
Directory.Delete("logs");
