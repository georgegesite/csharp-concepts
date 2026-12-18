// Skip ignores the first items and Take returns up to the next requested number. Here
// Skip(2).Take(2) produces 3, 4. For paging, start with a stable order and skip pageIndex *
// pageSize for a zero-based page index.

int[] numbers = { 1, 2, 3, 4, 5 };
var page = numbers.Skip(2).Take(2);
Console.WriteLine(string.Join(", ", page));
