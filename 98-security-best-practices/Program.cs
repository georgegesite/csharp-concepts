// Demonstrating parameterized queries (conceptual)
// A database parameter carries user input as data. When executing a query, the application binds
// the value to @name and keeps the SQL text fixed. This example prints the SQL and the value
// separately to illustrate the distinction.
string user = "Alice";
Console.WriteLine($"Use parameterized queries: SELECT * FROM Users WHERE Name = @name");
Console.WriteLine($"Parameter: @name = {user}");
Console.WriteLine("Never concatenate user input directly into SQL!");
