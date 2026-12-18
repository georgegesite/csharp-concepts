// With nullable reference analysis enabled, string? tells the compiler that null is allowed, and
// it warns about unsafe access. ?.Length returns null for a null string, and ?? supplies the
// displayed fallback of 0.

string? nullableString = null;
Console.WriteLine($"Length: {nullableString?.Length ?? 0}");
