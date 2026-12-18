// Parallel.For can run independent iterations concurrently. The upper bound is exclusive, so 0,
// 1, and 2 are processed, in an order that may vary. The call returns after the loop finishes.

Parallel.For(0, 3, i => Console.WriteLine($"Processing {i}"));
