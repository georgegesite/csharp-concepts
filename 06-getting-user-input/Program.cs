// Console.Write leaves the cursor on the same line as the prompt. ReadLine waits for a line and
// returns null if input ends. ?? uses "Guest" only on null, so pressing Enter on a blank line
// still gives an empty name.

Console.Write("What's your name? ");
string name = Console.ReadLine() ?? "Guest";

Console.Write("How old are you? ");
// TryParse returns true when the input fits in an int and puts the parsed value in the out
// variable age. Invalid input takes the else branch.
if (int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine($"Hi {name}! In 10 years you'll be {age + 10}.");
}
else
{
    Console.WriteLine($"Hi {name}! Age is just a number anyway.");
}
