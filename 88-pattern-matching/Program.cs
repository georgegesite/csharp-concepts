// A declaration pattern checks a runtime type and binds a typed variable in one step. When obj
// contains a string, str is available on the true branch and can call ToUpper directly.

object obj = "Hello";
if (obj is string str)
    Console.WriteLine(str.ToUpper());
