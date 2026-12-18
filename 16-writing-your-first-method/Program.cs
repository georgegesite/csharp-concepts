// Define the method
// In a top-level program this is a local function. static prevents it from capturing local
// variables around it, and void means it returns no value. Its body runs each time you call
// ShowWelcome().
static void ShowWelcome()
{
    Console.WriteLine("Welcome to our application!");
    Console.WriteLine("Let's get started.");
}

// Call the method
ShowWelcome(); // Calls our custom method
ShowWelcome(); // Can reuse it anytime!
