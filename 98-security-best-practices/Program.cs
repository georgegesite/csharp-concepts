// Demonstrating parameterized queries (conceptual)
string user = "Alice";
Console.WriteLine($"Use parameterized queries: SELECT * FROM Users WHERE Name = @name");
Console.WriteLine($"Parameter: @name = {user}");
Console.WriteLine("Never concatenate user input directly into SQL!");
