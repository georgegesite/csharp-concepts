int age = 20;
bool hasLicense = true;
string citizenship = "US";

bool canVote = age >= 18 && !string.IsNullOrEmpty(citizenship);
bool canDrive = age >= 16 && hasLicense;
bool isAdult = age >= 18 || age >= 16 && hasLicense;

Console.WriteLine($"Can vote: {canVote}");
Console.WriteLine($"Can drive: {canDrive}");
Console.WriteLine($"Considered adult: {isAdult}");
