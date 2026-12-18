// throw stops normal execution and transfers control to a matching catch block. The exception
// carries details such as its message. finally runs when control leaves the try or catch, so it
// is useful for cleanup after success or failure.

try
{
    throw new Exception("Error occurred!");
}
// This broad catch demonstrates the mechanism. Catch a specific exception type when your code
// knows how to handle that failure.
catch (Exception ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}
finally
{
    Console.WriteLine("Cleanup done");
}
