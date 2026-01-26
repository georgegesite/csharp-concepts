Console.Write("What's your name? ");
string name = Console.ReadLine() ?? "Guest";

Console.Write("How old are you? ");
if (int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine($"Hi {name}! In 10 years you'll be {age + 10}.");
}
else
{
    Console.WriteLine($"Hi {name}! Age is just a number anyway.");
}
