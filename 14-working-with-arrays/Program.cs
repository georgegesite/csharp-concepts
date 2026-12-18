// Creating arrays

// Fixed size without initial values.
// Array length is fixed at creation. An int array created with a length of 5 starts with five
// zeroes.
int[] numbers = new int[5];

//  The cleanest way to initialize an array with known values
string[] days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];
foreach (var day in days)
{
    Console.WriteLine(day);
}

// Traditional way to initialize an array with known values
// int[] scores = { 95, 87, 92 };
int[] scores = new int[] { 90, 85, 95 };


// Accessing elements (zero-based indexing)
Console.WriteLine($"First score: {scores[0]}");
Console.WriteLine($"Second score: {scores[1]}");
Console.WriteLine($"Array length: {scores.Length}");

// Looping through an array
// The last valid index is Length - 1. Use < Length to stay in range. i + 1 is only the display
// number.
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"Score {i + 1}: {scores[i]}");
}
