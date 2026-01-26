Singleton.Instance.DoWork();

class Singleton
{
    private static Singleton? _instance;
    public static Singleton Instance => _instance ??= new Singleton();
    private Singleton() { }
    public void DoWork() => Console.WriteLine("Singleton working");
}
