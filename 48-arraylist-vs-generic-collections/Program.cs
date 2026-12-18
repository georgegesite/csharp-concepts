// List<int> enforces integer elements at compile time and returns an int from its indexer.
// ArrayList stores values as object, so integers are boxed on insertion and must be unboxed on
// retrieval. List<int> avoids that overhead here.

List<int> numbers = new List<int> { 1, 2, 3 };
Console.WriteLine(numbers[0]); 
//Faster, type-safe and  No casting needed

// ArrayList is a legacy collection
