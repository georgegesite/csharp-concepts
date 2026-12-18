// null means no value is present. string? says a reference may be null. int? wraps an int so it
// can represent either a number or null.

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
// ?. evaluates the member access only when the receiver has a value. When username is null, the
// result is null, so the length is an int?.
int? length = username?.Length;
Console.WriteLine($"Length with null check: {length}");

int? valueLength = valueNumber?.ToString().Length;
Console.WriteLine($"Value length: {valueLength}");
