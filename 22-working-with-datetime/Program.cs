DateTime now = DateTime.Now;
DateTime today = DateTime.Today;
DateTime christmas = new DateTime(2025, 12, 25);

Console.WriteLine(now);
Console.WriteLine(christmas);

// Add time
DateTime nextWeek = now.AddDays(7);
Console.WriteLine(nextWeek);

// Find differences
TimeSpan difference = christmas.Subtract(today);
Console.WriteLine(difference.Days);

// Compare dates
bool isFuture = christmas > now;
Console.WriteLine(isFuture);
