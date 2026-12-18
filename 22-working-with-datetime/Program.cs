// DateTime.Now is the current local date and time. DateTime.Today is the current local date at
// midnight. The constructor below creates a fixed calendar date at midnight.

DateTime now = DateTime.Now;
DateTime today = DateTime.Today;
DateTime christmas = new DateTime(2025, 12, 25);

Console.WriteLine(now);
Console.WriteLine(christmas);

// Add time
// AddDays returns a new value. The original now variable keeps its original value.
DateTime nextWeek = now.AddDays(7);
Console.WriteLine(nextWeek);

// Find differences
// Subtracting dates gives a TimeSpan. Days is its whole-day component, and the sign is negative
// once today is past the target date.
TimeSpan difference = christmas.Subtract(today);
Console.WriteLine(difference.Days);

// Compare dates
bool isFuture = christmas > now;
Console.WriteLine(isFuture);
