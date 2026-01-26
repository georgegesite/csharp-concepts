// String (object) can be null
string? username = null;
Console.WriteLine($"Username: {username}");

// Use '?' to make it nullable
int? maybeNumber = null;
int? valueNumber = 42;

// Check before using
if (username != null)
{
    Console.WriteLine($"Username length: {username.Length}");
}

// Safe navigation operator
int? length = username?.Length;
Console.WriteLine($"Length with null check: {length}");

int? valueLength = valueNumber?.ToString().Length;
Console.WriteLine($"Value length: {valueLength}");
