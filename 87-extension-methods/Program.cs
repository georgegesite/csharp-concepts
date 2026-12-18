// An extension method lets callers use instance-style syntax for a static method. text.IsEmpty()
// binds to StringExtensions.IsEmpty(text), with text passed as the first argument.

string text = "";
Console.WriteLine($"Is empty: {text.IsEmpty()}");

static class StringExtensions
{
    // The this modifier marks the first parameter as the receiver for the extension method.
    // Define this kind of method in a static class.
    public static bool IsEmpty(this string str) => string.IsNullOrEmpty(str);
}
