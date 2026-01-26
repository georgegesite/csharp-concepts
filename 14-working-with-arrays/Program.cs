// Creating arrays
int[] numbers = new int[5];
int[] scores = { 95, 87, 92 };

// Accessing elements (zero-based indexing)
Console.WriteLine($"First score: {scores[0]}");
Console.WriteLine($"Second score: {scores[1]}");
Console.WriteLine($"Array length: {scores.Length}");

// Looping through an array
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"Score {i + 1}: {scores[i]}");
}
