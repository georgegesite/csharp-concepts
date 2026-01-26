var type = typeof(MyClass);
var method = type.GetMethod("MyMethod");
Console.WriteLine($"Method name: {method?.Name}");

class MyClass
{
    [Obsolete("Use NewMethod instead")]
    public void MyMethod() => Console.WriteLine("Old method");
}
