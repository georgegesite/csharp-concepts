// A switch expression maps an input to a result. C# checks the arms in order, and => gives the
// value for the first matching pattern. The discard pattern _ handles every remaining input.

int dayNumber = 1;
string dayName = dayNumber switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    _ => "Unknown Day"
};
Console.WriteLine($"Today is: {dayName}");
