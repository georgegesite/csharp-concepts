MyCollection<int> collection = new MyCollection<int> { 1, 2 };
collection.Print(); // Output: 1, 2

class MyCollection<T> : List<T>
{
    public void Print() => Console.WriteLine(string.Join(", ", this));
}
