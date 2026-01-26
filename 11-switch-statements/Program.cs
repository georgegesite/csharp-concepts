int dayNumber = 1;
string dayName = dayNumber switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    _ => "Unknown Day"
};
Console.WriteLine($"Today is: {dayName}");
