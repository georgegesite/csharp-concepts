string text = "";
Console.WriteLine($"Is empty: {text.IsEmpty()}");

static class StringExtensions
{
    public static bool IsEmpty(this string str) => string.IsNullOrEmpty(str);
}
