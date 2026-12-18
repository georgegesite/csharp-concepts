// MyCollection<T> extends List<T> with a Print method. The same class works with int and string
// while preserving the element type at compile time.

MyCollection<int> collection = new MyCollection<int> { 1, 2 };
collection.Print(); // Output: 1, 2
MyCollection<String> stringCollection = new MyCollection<String> {"Test0", "Test2"};
stringCollection.Print();
class MyCollection<T> : List<T>
{
    // this refers to the current collection. Its inherited enumeration lets string.Join read the
    // items in order.
    public void Print() => Console.WriteLine(string.Join(", ", this));
}


