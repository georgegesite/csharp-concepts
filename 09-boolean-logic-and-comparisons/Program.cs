int age = 20;
bool hasLicense = true;
string citizenship = "US";

// Comparisons produce bool values. && requires both conditions, || requires at least one, and !
// reverses a condition. && and || skip the right side when the left side already determines the
// result.
bool canVote = age >= 18 && !string.IsNullOrEmpty(citizenship);
bool canDrive = age >= 16 && hasLicense;
// && binds more tightly than ||. Read this as (age >= 18) || (age >= 16 && hasLicense).
bool isAdult = age >= 18 || age >= 16 && hasLicense;

Console.WriteLine($"Can vote: {canVote}");
Console.WriteLine($"Can drive: {canDrive}");
Console.WriteLine($"Considered adult: {isAdult}");
