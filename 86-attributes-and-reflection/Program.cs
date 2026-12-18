// Reflection inspects type metadata at runtime. typeof returns the type description, and
// GetMethod looks up a public method by name. ?. handles a missing match. This example reads the
// method name.

var type = typeof(MyClass);
var method = type.GetMethod("MyMethod");
Console.WriteLine($"Method name: {method?.Name}");

class MyClass
{
    // An attribute attaches metadata to a declaration. Obsolete tells the compiler to warn at
    // call sites. Reflection can also inspect attributes at runtime.
    [Obsolete("Use NewMethod instead")]
    public void MyMethod() => Console.WriteLine("Old method");
}
