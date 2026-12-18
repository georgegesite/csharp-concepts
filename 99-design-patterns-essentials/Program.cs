// The Singleton pattern gives callers a shared instance through one access point. The private
// constructor limits creation to this class, and ??= creates the instance lazily when the field
// is null.

Singleton.Instance.DoWork();

class Singleton
{
    private static Singleton? _instance;
    // This simple lazy initializer can race on concurrent first access. Lazy<Singleton> can
    // provide thread-safe initialization when multiple threads share the instance.
    public static Singleton Instance => _instance ??= new Singleton();
    private Singleton() { }
    public void DoWork() => Console.WriteLine("Singleton working");
}
