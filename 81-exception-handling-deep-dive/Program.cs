try
{
    throw new Exception("Error occurred!");
}
catch (Exception ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}
finally
{
    Console.WriteLine("Cleanup done");
}
